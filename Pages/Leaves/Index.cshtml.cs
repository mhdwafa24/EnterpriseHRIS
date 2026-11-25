using EnterpriseHRIS.Data;
using EnterpriseHRIS.Models;
using EnterpriseHRIS.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace EnterpriseHRIS.Pages.Leaves;

public class IndexModel : PageModel
{
    private readonly AppDbContext _context;
    private readonly ICurrentUserService _currentUserService;
    private readonly IApprovalService _approvalService;

    public IndexModel(AppDbContext context, ICurrentUserService currentUserService, IApprovalService approvalService)
    {
        _context = context;
        _currentUserService = currentUserService;
        _approvalService = approvalService;
    }

    public List<LeaveBalance> Balances { get; set; } = new();
    public List<LeaveRequest> Requests { get; set; } = new();
    public List<LeaveType> LeaveTypes { get; set; } = new();

    [BindProperty]
    public Guid SelectedLeaveTypeId { get; set; }
    [BindProperty]
    public DateTime StartDate { get; set; } = DateTime.Today.AddDays(1);
    [BindProperty]
    public DateTime EndDate { get; set; } = DateTime.Today.AddDays(2);
    [BindProperty]
    public string Reason { get; set; } = string.Empty;
    [BindProperty]
    public string? AttachmentDocName { get; set; }

    public string? AlertMessage { get; set; }
    public bool AlertSuccess { get; set; }

    public async Task OnGetAsync()
    {
        var emp = _currentUserService.CurrentEmployee;
        if (emp != null)
        {
            Balances = await _context.LeaveBalances
                .Include(b => b.LeaveType)
                .Where(b => b.EmployeeId == emp.Id)
                .ToListAsync();

            Requests = await _context.LeaveRequests
                .Include(r => r.LeaveType)
                .Include(r => r.Employee)
                .Where(r => r.EmployeeId == emp.Id)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }

        LeaveTypes = await _context.LeaveTypes.Where(t => t.IsActive).ToListAsync();
    }

    public async Task<IActionResult> OnPostSubmitLeaveAsync()
    {
        var emp = _currentUserService.CurrentEmployee;
        if (emp == null)
            return RedirectToPage();

        if (EndDate < StartDate)
        {
            AlertMessage = "Tanggal selesai cuti tidak boleh mendahului tanggal mulai!";
            AlertSuccess = false;
            await OnGetAsync();
            return Page();
        }

        int totalDays = (int)(EndDate.Date - StartDate.Date).TotalDays + 1;

        // Check balance
        var balance = await _context.LeaveBalances
            .FirstOrDefaultAsync(b => b.EmployeeId == emp.Id && b.LeaveTypeId == SelectedLeaveTypeId && b.PeriodYear == StartDate.Year);

        if (balance != null && balance.RemainingQuota < totalDays)
        {
            AlertMessage = $"Saldo cuti tidak mencukupi! Sisa kuota tersedia: {balance.RemainingQuota} hari, pengajuan: {totalDays} hari.";
            AlertSuccess = false;
            await OnGetAsync();
            return Page();
        }

        // Generate Request Number: LV-YYYYMM-XXX
        string prefix = $"LV-{DateTime.Today:yyyyMM}-";
        int count = await _context.LeaveRequests.CountAsync(r => r.RequestNumber.StartsWith(prefix));
        string docNumber = $"{prefix}{(count + 1):D3}";

        var request = new LeaveRequest
        {
            RequestNumber = docNumber,
            EmployeeId = emp.Id,
            LeaveTypeId = SelectedLeaveTypeId,
            StartDate = StartDate,
            EndDate = EndDate,
            TotalDays = totalDays,
            Reason = Reason,
            AttachmentUrl = !string.IsNullOrWhiteSpace(AttachmentDocName) ? $"/docs/surat_sakit_{Guid.NewGuid().ToString().Substring(0, 8)}.pdf" : null,
            Status = ApprovalStatus.PendingDeptHead,
            CreatedAt = DateTime.UtcNow
        };

        _context.LeaveRequests.Add(request);

        // Reserve quota temporarily
        if (balance != null)
        {
            balance.ReservedQuota += totalDays;
        }

        await _context.SaveChangesAsync();

        // Register to Approval Engine
        await _approvalService.CreateApprovalAsync("Leave", request.Id, request.RequestNumber, emp.Id);

        AlertMessage = $"Pengajuan cuti {docNumber} ({totalDays} hari) berhasil diajukan dan masuk ke antrean persetujuan atasan!";
        AlertSuccess = true;

        await OnGetAsync();
        return Page();
    }
}
