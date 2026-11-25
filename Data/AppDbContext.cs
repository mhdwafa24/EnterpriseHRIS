using EnterpriseHRIS.Models;
using Microsoft.EntityFrameworkCore;

namespace EnterpriseHRIS.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<UserRole> UserRoles => Set<UserRole>();
    public DbSet<Department> Departments => Set<Department>();
    public DbSet<Position> Positions => Set<Position>();
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<WorkLocation> WorkLocations => Set<WorkLocation>();
    public DbSet<Shift> Shifts => Set<Shift>();
    public DbSet<AttendanceRecord> AttendanceRecords => Set<AttendanceRecord>();
    public DbSet<AttendanceCorrection> AttendanceCorrections => Set<AttendanceCorrection>();
    public DbSet<LeaveType> LeaveTypes => Set<LeaveType>();
    public DbSet<LeaveBalance> LeaveBalances => Set<LeaveBalance>();
    public DbSet<LeaveRequest> LeaveRequests => Set<LeaveRequest>();
    public DbSet<OvertimeRequest> OvertimeRequests => Set<OvertimeRequest>();
    public DbSet<MedicalPolicy> MedicalPolicies => Set<MedicalPolicy>();
    public DbSet<MedicalEntitlement> MedicalEntitlements => Set<MedicalEntitlement>();
    public DbSet<MedicalClaim> MedicalClaims => Set<MedicalClaim>();
    public DbSet<EmployeeLoan> EmployeeLoans => Set<EmployeeLoan>();
    public DbSet<PayrollPeriod> PayrollPeriods => Set<PayrollPeriod>();
    public DbSet<PayrollCalculation> PayrollCalculations => Set<PayrollCalculation>();
    public DbSet<ApprovalInstance> ApprovalInstances => Set<ApprovalInstance>();
    public DbSet<ApprovalHistory> ApprovalHistories => Set<ApprovalHistory>();
    public DbSet<Delegation> Delegations => Set<Delegation>();
    public DbSet<Asset> Assets => Set<Asset>();
    public DbSet<AssetAssignment> AssetAssignments => Set<AssetAssignment>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
    public DbSet<ReimbursementClaim> ReimbursementClaims => Set<ReimbursementClaim>();
    public DbSet<ReimbursementItem> ReimbursementItems => Set<ReimbursementItem>();
    public DbSet<BusinessTrip> BusinessTrips => Set<BusinessTrip>();
    public DbSet<KpiItem> KpiItems => Set<KpiItem>();
    public DbSet<OnboardingTaskItem> OnboardingTaskItems => Set<OnboardingTaskItem>();
    public DbSet<Candidate> Candidates => Set<Candidate>();
    // Phase 3
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<Announcement> Announcements => Set<Announcement>();
    public DbSet<PerformanceReview> PerformanceReviews => Set<PerformanceReview>();
    public DbSet<TrainingSession> TrainingSessions => Set<TrainingSession>();
    public DbSet<TrainingParticipant> TrainingParticipants => Set<TrainingParticipant>();
    public DbSet<EmployeeDocument> EmployeeDocuments => Set<EmployeeDocument>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Many-to-many User <-> Role
        modelBuilder.Entity<UserRole>()
            .HasKey(ur => new { ur.UserId, ur.RoleId });

        modelBuilder.Entity<UserRole>()
            .HasOne(ur => ur.User)
            .WithMany(u => u.UserRoles)
            .HasForeignKey(ur => ur.UserId);

        modelBuilder.Entity<UserRole>()
            .HasOne(ur => ur.Role)
            .WithMany(r => r.UserRoles)
            .HasForeignKey(ur => ur.RoleId);

        // Employee Relations
        modelBuilder.Entity<Employee>()
            .HasOne(e => e.Department)
            .WithMany(d => d.Employees)
            .HasForeignKey(e => e.DepartmentId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Employee>()
            .HasOne(e => e.Position)
            .WithMany(p => p.Employees)
            .HasForeignKey(e => e.PositionId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Employee>()
            .HasOne(e => e.Manager)
            .WithMany()
            .HasForeignKey(e => e.ManagerId)
            .OnDelete(DeleteBehavior.Restrict);

        // Department Head relation
        modelBuilder.Entity<Department>()
            .HasOne(d => d.HeadEmployee)
            .WithMany()
            .HasForeignKey(d => d.HeadEmployeeId)
            .OnDelete(DeleteBehavior.SetNull);

        // Attendance Correction
        modelBuilder.Entity<AttendanceCorrection>()
            .HasOne(ac => ac.Employee)
            .WithMany()
            .HasForeignKey(ac => ac.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);

        // Leave Requests
        modelBuilder.Entity<LeaveRequest>()
            .HasOne(lr => lr.Employee)
            .WithMany(e => e.LeaveRequests)
            .HasForeignKey(lr => lr.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<LeaveRequest>()
            .HasOne(lr => lr.SubstituteEmployee)
            .WithMany()
            .HasForeignKey(lr => lr.SubstituteEmployeeId)
            .OnDelete(DeleteBehavior.SetNull);

        // Overtime
        modelBuilder.Entity<OvertimeRequest>()
            .HasOne(o => o.Employee)
            .WithMany(e => e.OvertimeRequests)
            .HasForeignKey(o => o.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);

        // Medical Claims
        modelBuilder.Entity<MedicalClaim>()
            .HasOne(m => m.Employee)
            .WithMany(e => e.MedicalClaims)
            .HasForeignKey(m => m.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);

        // Loans
        modelBuilder.Entity<EmployeeLoan>()
            .HasOne(l => l.Employee)
            .WithMany(e => e.EmployeeLoans)
            .HasForeignKey(l => l.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);

        // Assets
        modelBuilder.Entity<AssetAssignment>()
            .HasOne(a => a.Employee)
            .WithMany(e => e.AssetAssignments)
            .HasForeignKey(a => a.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<AssetAssignment>()
            .HasOne(a => a.Asset)
            .WithMany()
            .HasForeignKey(a => a.AssetId)
            .OnDelete(DeleteBehavior.Restrict);

        // Approvals
        modelBuilder.Entity<ApprovalInstance>()
            .HasOne(a => a.Applicant)
            .WithMany()
            .HasForeignKey(a => a.ApplicantId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ApprovalInstance>()
            .HasOne(a => a.CurrentApprover)
            .WithMany()
            .HasForeignKey(a => a.CurrentApproverId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<ApprovalHistory>()
            .HasOne(h => h.Approver)
            .WithMany()
            .HasForeignKey(h => h.ApproverId)
            .OnDelete(DeleteBehavior.Restrict);

        // Delegations
        modelBuilder.Entity<Delegation>()
            .HasOne(d => d.Delegator)
            .WithMany()
            .HasForeignKey(d => d.DelegatorId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Delegation>()
            .HasOne(d => d.Delegatee)
            .WithMany()
            .HasForeignKey(d => d.DelegateeId)
            .OnDelete(DeleteBehavior.Restrict);

        // Reimbursements
        modelBuilder.Entity<ReimbursementClaim>()
            .HasOne(r => r.Employee)
            .WithMany()
            .HasForeignKey(r => r.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ReimbursementItem>()
            .HasOne(ri => ri.ReimbursementClaim)
            .WithMany(r => r.Items)
            .HasForeignKey(ri => ri.ReimbursementClaimId)
            .OnDelete(DeleteBehavior.Cascade);

        // Business Trips
        modelBuilder.Entity<BusinessTrip>()
            .HasOne(bt => bt.Employee)
            .WithMany()
            .HasForeignKey(bt => bt.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);

        // KPI
        modelBuilder.Entity<KpiItem>()
            .HasOne(k => k.Employee)
            .WithMany()
            .HasForeignKey(k => k.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);

        // Onboarding Tasks
        modelBuilder.Entity<OnboardingTaskItem>()
            .HasOne(ot => ot.Employee)
            .WithMany()
            .HasForeignKey(ot => ot.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);

        // Unique indexes
        modelBuilder.Entity<Employee>()
            .HasIndex(e => e.Nik)
            .IsUnique();

        modelBuilder.Entity<Employee>()
            .HasIndex(e => e.Email)
            .IsUnique();

        modelBuilder.Entity<User>()
            .HasIndex(u => u.Username)
            .IsUnique();

        modelBuilder.Entity<User>()
            .HasIndex(u => u.Email)
            .IsUnique();

        modelBuilder.Entity<LeaveRequest>()
            .HasIndex(lr => lr.RequestNumber)
            .IsUnique();

        modelBuilder.Entity<MedicalClaim>()
            .HasIndex(mc => mc.ClaimNumber)
            .IsUnique();

        modelBuilder.Entity<PayrollPeriod>()
            .HasIndex(pp => pp.PeriodCode)
            .IsUnique();

        // Phase 3: Notifications
        modelBuilder.Entity<Notification>()
            .HasOne(n => n.User)
            .WithMany()
            .HasForeignKey(n => n.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        // Phase 3: Announcements
        modelBuilder.Entity<Announcement>()
            .HasOne(a => a.Author)
            .WithMany()
            .HasForeignKey(a => a.AuthorId)
            .OnDelete(DeleteBehavior.Restrict);

        // Phase 3: Performance Reviews
        modelBuilder.Entity<PerformanceReview>()
            .HasOne(pr => pr.Reviewee)
            .WithMany()
            .HasForeignKey(pr => pr.RevieweeId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<PerformanceReview>()
            .HasOne(pr => pr.Reviewer)
            .WithMany()
            .HasForeignKey(pr => pr.ReviewerId)
            .OnDelete(DeleteBehavior.Restrict);

        // Phase 3: Training Sessions
        modelBuilder.Entity<TrainingSession>()
            .HasOne(ts => ts.Organizer)
            .WithMany()
            .HasForeignKey(ts => ts.OrganizerId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<TrainingParticipant>()
            .HasOne(tp => tp.TrainingSession)
            .WithMany(ts => ts.Participants)
            .HasForeignKey(tp => tp.TrainingSessionId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<TrainingParticipant>()
            .HasOne(tp => tp.Employee)
            .WithMany()
            .HasForeignKey(tp => tp.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);

        // Phase 3: Employee Documents
        modelBuilder.Entity<EmployeeDocument>()
            .HasOne(ed => ed.Employee)
            .WithMany()
            .HasForeignKey(ed => ed.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<EmployeeDocument>()
            .HasOne(ed => ed.UploadedBy)
            .WithMany()
            .HasForeignKey(ed => ed.UploadedById)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
