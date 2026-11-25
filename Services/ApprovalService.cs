using EnterpriseHRIS.Data;
using EnterpriseHRIS.Models;
using Microsoft.EntityFrameworkCore;

namespace EnterpriseHRIS.Services;

public interface IApprovalService
{
    Task<ApprovalInstance> CreateApprovalAsync(string docType, Guid docId, string docNumber, Guid applicantId);
    Task<(bool Success, string Message)> ProcessActionAsync(Guid instanceId, Guid approverId, string action, string? notes);
    Task<List<ApprovalInstance>> GetPendingApprovalsForUserAsync(Guid employeeId, UserRoleType role);
    Task<List<ApprovalInstance>> GetAllApprovalsAsync();
}

public class ApprovalService : IApprovalService
{
    private readonly AppDbContext _context;

    public ApprovalService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<ApprovalInstance> CreateApprovalAsync(string docType, Guid docId, string docNumber, Guid applicantId)
    {
        var applicant = await _context.Employees
            .Include(e => e.Department)
            .Include(e => e.Position)
            .FirstOrDefaultAsync(e => e.Id == applicantId);

        if (applicant == null)
            throw new InvalidOperationException("Applicant employee not found.");

        Guid? nextApproverId = null;

        // Determine First Step Approver
        if (applicant.Department.HeadEmployeeId == applicant.Id)
        {
            // Applicant is Dept Head -> Next is Direksi
            var director = await _context.Employees
                .Include(e => e.Position)
                .FirstOrDefaultAsync(e => e.Position.Code == "CFO" || e.Position.Code == "CEO");
            nextApproverId = director?.Id;
        }
        else
        {
            // Applicant is Staff -> Next is Manager / Dept Head
            nextApproverId = applicant.ManagerId ?? applicant.Department.HeadEmployeeId;
        }

        var instance = new ApprovalInstance
        {
            DocumentType = docType,
            DocumentId = docId,
            DocumentNumber = docNumber,
            ApplicantId = applicantId,
            CurrentStep = 1,
            CurrentApproverId = nextApproverId,
            Status = ApprovalStatus.PendingDeptHead
        };

        _context.ApprovalInstances.Add(instance);
        await _context.SaveChangesAsync();
        return instance;
    }

    public async Task<(bool Success, string Message)> ProcessActionAsync(Guid instanceId, Guid approverId, string action, string? notes)
    {
        using var tx = await _context.Database.BeginTransactionAsync();
        try
        {
            var instance = await _context.ApprovalInstances
                .Include(a => a.Applicant)
                    .ThenInclude(ap => ap.Department)
                .Include(a => a.Histories)
                .FirstOrDefaultAsync(a => a.Id == instanceId);

            if (instance == null)
                return (false, "Approval instance not found.");

            // Anti-Self Approval Check
            if (instance.ApplicantId == approverId)
            {
                return (false, "Anti-Fraud Policy: Karyawan dilarang menyetujui pengajuannya sendiri!");
            }

            // Verify Approver Identity / Delegation
            var approver = await _context.Employees
                .Include(e => e.Department)
                .Include(e => e.Position)
                .FirstOrDefaultAsync(e => e.Id == approverId);

            if (approver == null)
                return (false, "Approver record not found.");

            // Record History
            var history = new ApprovalHistory
            {
                ApprovalInstanceId = instance.Id,
                StepNumber = instance.CurrentStep,
                ApproverId = approverId,
                Action = action,
                DecisionNotes = notes,
                ActionTimestamp = DateTime.UtcNow
            };
            _context.ApprovalHistories.Add(history);

            if (action.Equals("Rejected", StringComparison.OrdinalIgnoreCase))
            {
                instance.Status = ApprovalStatus.Rejected;
                instance.CurrentApproverId = null;

                // Release reservations if any
                await HandlePostRejectionAsync(instance);
                await _context.SaveChangesAsync();
                await tx.CommitAsync();
                return (true, $"Pengajuan {instance.DocumentNumber} telah DITOLAK.");
            }
            else if (action.Equals("RevisionRequested", StringComparison.OrdinalIgnoreCase))
            {
                instance.Status = ApprovalStatus.RevisionRequested;
                await _context.SaveChangesAsync();
                await tx.CommitAsync();
                return (true, $"Permintaan revisi telah dikirimkan ke pemohon untuk pengajuan {instance.DocumentNumber}.");
            }

            // ACTION: APPROVED
            bool isApplicantDeptHead = instance.Applicant.Department.HeadEmployeeId == instance.ApplicantId;

            if (instance.CurrentStep == 1)
            {
                // Advance to Step 2: HRD Final Verification
                var hrdHead = await _context.Employees
                    .FirstOrDefaultAsync(e => e.Position.Code == "MGR-HR");

                instance.CurrentStep = 2;
                instance.CurrentApproverId = hrdHead?.Id;
                instance.Status = ApprovalStatus.PendingHrd;

                await _context.SaveChangesAsync();
                await tx.CommitAsync();
                return (true, $"Persetujuan Tahap 1 disetujui. Pengajuan diteruskan ke HRD untuk verifikasi final.");
            }
            else
            {
                // Step 2 Approved -> Final Approval!
                instance.Status = ApprovalStatus.Approved;
                instance.CurrentApproverId = null;

                // Execute domain specific completion
                await HandlePostApprovalAsync(instance);

                await _context.SaveChangesAsync();
                await tx.CommitAsync();
                return (true, $"Pengajuan {instance.DocumentNumber} telah SEPENUHNYA DISETUJUI dan diproses!");
            }
        }
        catch (Exception ex)
        {
            await tx.RollbackAsync();
            return (false, $"Terjadi kesalahan transaksi: {ex.Message}");
        }
    }

    private async Task HandlePostApprovalAsync(ApprovalInstance instance)
    {
        if (instance.DocumentType == "Leave")
        {
            var req = await _context.LeaveRequests.FirstOrDefaultAsync(r => r.Id == instance.DocumentId);
            if (req != null)
            {
                req.Status = ApprovalStatus.Approved;

                // Atomically deduct leave balance
                var balance = await _context.LeaveBalances
                    .FirstOrDefaultAsync(b => b.EmployeeId == req.EmployeeId && b.LeaveTypeId == req.LeaveTypeId && b.PeriodYear == req.StartDate.Year);

                if (balance != null)
                {
                    balance.UsedQuota += req.TotalDays;
                    balance.ReservedQuota = Math.Max(0, balance.ReservedQuota - req.TotalDays);
                }
            }
        }
        else if (instance.DocumentType == "Medical")
        {
            var claim = await _context.MedicalClaims.FirstOrDefaultAsync(c => c.Id == instance.DocumentId);
            if (claim != null)
            {
                claim.Status = ApprovalStatus.Approved;
                claim.PaymentStatus = PaymentStatus.ApprovedForPayment;

                var entitlement = await _context.MedicalEntitlements
                    .FirstOrDefaultAsync(m => m.EmployeeId == claim.EmployeeId && m.PeriodYear == claim.ServiceDate.Year);

                if (entitlement != null)
                {
                    entitlement.UsedAmount += claim.ApprovedAmount > 0 ? claim.ApprovedAmount : claim.EligibleAmount;
                    entitlement.ReservedAmount = Math.Max(0, entitlement.ReservedAmount - claim.TotalReceiptAmount);
                }
            }
        }
        else if (instance.DocumentType == "Overtime")
        {
            var ot = await _context.OvertimeRequests.FirstOrDefaultAsync(o => o.Id == instance.DocumentId);
            if (ot != null)
            {
                ot.Status = ApprovalStatus.Approved;
            }
        }
        else if (instance.DocumentType == "AttendanceCorrection")
        {
            var corr = await _context.AttendanceCorrections.FirstOrDefaultAsync(c => c.Id == instance.DocumentId);
            if (corr != null)
            {
                corr.Status = ApprovalStatus.Approved;

                var targetRecord = await _context.AttendanceRecords
                    .FirstOrDefaultAsync(a => a.EmployeeId == corr.EmployeeId && a.WorkDate.Date == corr.TargetDate.Date);

                if (targetRecord != null)
                {
                    targetRecord.ClockInTime = corr.TargetDate.Date.Add(corr.CorrectedClockIn);
                    targetRecord.ClockOutTime = corr.TargetDate.Date.Add(corr.CorrectedClockOut);
                    targetRecord.WorkHours = Math.Max(0, (corr.CorrectedClockOut - corr.CorrectedClockIn).TotalHours);
                    targetRecord.LateMinutes = 0;
                    targetRecord.Status = AttendanceStatus.Present;
                    targetRecord.Notes = $"Dikoreksi via {corr.RequestNumber}: {corr.Reason}";
                }
                else
                {
                    var shift = await _context.Shifts.FirstOrDefaultAsync();
                    if (shift != null)
                    {
                        _context.AttendanceRecords.Add(new AttendanceRecord
                        {
                            EmployeeId = corr.EmployeeId,
                            ShiftId = shift.Id,
                            WorkDate = corr.TargetDate.Date,
                            ClockInTime = corr.TargetDate.Date.Add(corr.CorrectedClockIn),
                            ClockOutTime = corr.TargetDate.Date.Add(corr.CorrectedClockOut),
                            WorkHours = Math.Max(0, (corr.CorrectedClockOut - corr.CorrectedClockIn).TotalHours),
                            LateMinutes = 0,
                            Status = AttendanceStatus.Present,
                            Notes = $"Koreksi Manual {corr.RequestNumber}: {corr.Reason}"
                        });
                    }
                }
            }
        }
        else if (instance.DocumentType == "Reimbursement")
        {
            var reimb = await _context.ReimbursementClaims.FirstOrDefaultAsync(r => r.Id == instance.DocumentId);
            if (reimb != null)
            {
                reimb.Status = ApprovalStatus.Approved;
                reimb.PaymentStatus = PaymentStatus.ApprovedForPayment;
            }
        }
        else if (instance.DocumentType == "BusinessTrip")
        {
            var trip = await _context.BusinessTrips.FirstOrDefaultAsync(b => b.Id == instance.DocumentId);
            if (trip != null)
            {
                trip.Status = ApprovalStatus.Approved;
            }
        }
        else if (instance.DocumentType == "Loan")
        {
            var loan = await _context.EmployeeLoans.FirstOrDefaultAsync(l => l.Id == instance.DocumentId);
            if (loan != null)
            {
                loan.Status = ApprovalStatus.Approved;
            }
        }
    }

    private async Task HandlePostRejectionAsync(ApprovalInstance instance)
    {
        if (instance.DocumentType == "Leave")
        {
            var req = await _context.LeaveRequests.FirstOrDefaultAsync(r => r.Id == instance.DocumentId);
            if (req != null)
            {
                req.Status = ApprovalStatus.Rejected;
                var balance = await _context.LeaveBalances
                    .FirstOrDefaultAsync(b => b.EmployeeId == req.EmployeeId && b.LeaveTypeId == req.LeaveTypeId && b.PeriodYear == req.StartDate.Year);
                if (balance != null)
                {
                    balance.ReservedQuota = Math.Max(0, balance.ReservedQuota - req.TotalDays);
                }
            }
        }
        else if (instance.DocumentType == "Medical")
        {
            var claim = await _context.MedicalClaims.FirstOrDefaultAsync(c => c.Id == instance.DocumentId);
            if (claim != null)
            {
                claim.Status = ApprovalStatus.Rejected;
                var entitlement = await _context.MedicalEntitlements
                    .FirstOrDefaultAsync(m => m.EmployeeId == claim.EmployeeId && m.PeriodYear == claim.ServiceDate.Year);
                if (entitlement != null)
                {
                    entitlement.ReservedAmount = Math.Max(0, entitlement.ReservedAmount - claim.TotalReceiptAmount);
                }
            }
        }
        else if (instance.DocumentType == "AttendanceCorrection")
        {
            var corr = await _context.AttendanceCorrections.FirstOrDefaultAsync(c => c.Id == instance.DocumentId);
            if (corr != null)
            {
                corr.Status = ApprovalStatus.Rejected;
            }
        }
        else if (instance.DocumentType == "Reimbursement")
        {
            var reimb = await _context.ReimbursementClaims.FirstOrDefaultAsync(r => r.Id == instance.DocumentId);
            if (reimb != null)
            {
                reimb.Status = ApprovalStatus.Rejected;
            }
        }
        else if (instance.DocumentType == "BusinessTrip")
        {
            var trip = await _context.BusinessTrips.FirstOrDefaultAsync(b => b.Id == instance.DocumentId);
            if (trip != null)
            {
                trip.Status = ApprovalStatus.Rejected;
            }
        }
        else if (instance.DocumentType == "Loan")
        {
            var loan = await _context.EmployeeLoans.FirstOrDefaultAsync(l => l.Id == instance.DocumentId);
            if (loan != null)
            {
                loan.Status = ApprovalStatus.Rejected;
            }
        }
    }

    public async Task<List<ApprovalInstance>> GetPendingApprovalsForUserAsync(Guid employeeId, UserRoleType role)
    {
        if (role == UserRoleType.AdminHrd)
        {
            // HRD can see all pending HRD step
            return await _context.ApprovalInstances
                .Include(a => a.Applicant)
                    .ThenInclude(ap => ap.Department)
                .Include(a => a.Applicant)
                    .ThenInclude(ap => ap.Position)
                .Where(a => a.Status == ApprovalStatus.PendingHrd)
                .OrderByDescending(a => a.CreatedAt)
                .ToListAsync();
        }

        return await _context.ApprovalInstances
            .Include(a => a.Applicant)
                .ThenInclude(ap => ap.Department)
            .Include(a => a.Applicant)
                .ThenInclude(ap => ap.Position)
            .Where(a => a.CurrentApproverId == employeeId && (a.Status == ApprovalStatus.PendingDeptHead || a.Status == ApprovalStatus.PendingDirector || a.Status == ApprovalStatus.PendingHrd))
            .OrderByDescending(a => a.CreatedAt)
            .ToListAsync();
    }

    public async Task<List<ApprovalInstance>> GetAllApprovalsAsync()
    {
        return await _context.ApprovalInstances
            .Include(a => a.Applicant)
                .ThenInclude(ap => ap.Department)
            .Include(a => a.Applicant)
                .ThenInclude(ap => ap.Position)
            .Include(a => a.Histories)
                .ThenInclude(h => h.Approver)
            .OrderByDescending(a => a.CreatedAt)
            .ToListAsync();
    }
}
