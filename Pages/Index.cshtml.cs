using EnterpriseHRIS.Data;
using EnterpriseHRIS.Models;
using EnterpriseHRIS.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace EnterpriseHRIS.Pages;

public class IndexModel : PageModel
{
    private readonly AppDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public IndexModel(AppDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public Employee CurrentEmp { get; set; } = null!;
    public UserRoleType ActiveRole { get; set; }
    public AttendanceRecord? TodayAttendance { get; set; }
    public List<AttendanceRecord> WeeklyAttendance { get; set; } = new();
    public LeaveBalance? AnnualLeaveBalance { get; set; }
    public MedicalEntitlement? ActiveMedicalEntitlement { get; set; }
    public AssetAssignment? AssignedLaptop { get; set; }
    public int PendingApprovalsCount { get; set; }
    public int TotalEmployeesCount { get; set; }
    public List<OnboardingTaskItem> OnboardingTasks { get; set; } = new();
    public int OnboardingPercentage { get; set; } = 42;

    public async Task OnGetAsync()
    {
        ActiveRole = _currentUserService.CurrentRole;
        var emp = _currentUserService.CurrentEmployee;

        if (emp == null)
        {
            // Default to Nixtio or first employee
            emp = await _context.Employees
                .Include(e => e.Department)
                .Include(e => e.Position)
                .FirstOrDefaultAsync(e => e.Nik == "EMP-0350")
                ?? await _context.Employees.Include(e => e.Department).Include(e => e.Position).FirstAsync();
        }

        CurrentEmp = emp;

        var today = DateTime.Today;
        TodayAttendance = await _context.AttendanceRecords
            .FirstOrDefaultAsync(a => a.EmployeeId == CurrentEmp.Id && a.WorkDate == today);

        // Weekly attendance for bar chart (last 7 days)
        WeeklyAttendance = await _context.AttendanceRecords
            .Where(a => a.EmployeeId == CurrentEmp.Id && a.WorkDate >= today.AddDays(-6) && a.WorkDate <= today)
            .OrderBy(a => a.WorkDate)
            .ToListAsync();

        AnnualLeaveBalance = await _context.LeaveBalances
            .Include(b => b.LeaveType)
            .FirstOrDefaultAsync(b => b.EmployeeId == CurrentEmp.Id && b.LeaveType.Code == "CT-01");

        ActiveMedicalEntitlement = await _context.MedicalEntitlements
            .Include(m => m.MedicalPolicy)
            .FirstOrDefaultAsync(m => m.EmployeeId == CurrentEmp.Id);

        AssignedLaptop = await _context.AssetAssignments
            .Include(a => a.Asset)
            .FirstOrDefaultAsync(a => a.EmployeeId == CurrentEmp.Id);

        PendingApprovalsCount = await _context.ApprovalInstances
            .CountAsync(a => a.Status == ApprovalStatus.PendingDeptHead || a.Status == ApprovalStatus.PendingHrd || a.Status == ApprovalStatus.PendingDirector);

        TotalEmployeesCount = await _context.Employees.CountAsync(e => e.IsActive);

        // Onboarding tasks
        OnboardingTasks = await _context.OnboardingTaskItems
            .Where(t => t.EmployeeId == CurrentEmp.Id)
            .OrderBy(t => t.SortOrder)
            .ToListAsync();

        if (OnboardingTasks.Any())
        {
            int completed = OnboardingTasks.Count(t => t.IsCompleted);
            OnboardingPercentage = (completed * 100) / OnboardingTasks.Count;
        }
    }

    public async Task<IActionResult> OnPostToggleTaskAsync(Guid taskId)
    {
        var task = await _context.OnboardingTaskItems.FindAsync(taskId);
        if (task != null)
        {
            task.IsCompleted = !task.IsCompleted;
            task.CompletedAt = task.IsCompleted ? DateTime.UtcNow : null;
            await _context.SaveChangesAsync();
        }
        return RedirectToPage();
    }
}
