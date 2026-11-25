using EnterpriseHRIS.Data;
using EnterpriseHRIS.Models;
using EnterpriseHRIS.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace EnterpriseHRIS.Pages.Overtime;

public class IndexModel : PageModel
{
    private readonly AppDbContext _context;
    private readonly ICurrentUserService _currentUserService;
    private readonly IPayrollService _payrollService;
    private readonly IApprovalService _approvalService;

    public IndexModel(AppDbContext context, ICurrentUserService currentUserService, IPayrollService payrollService, IApprovalService approvalService)
    {
        _context = context;
        _currentUserService = currentUserService;
        _payrollService = payrollService;
        _approvalService = approvalService;
    }

    public List<OvertimeRequest> OvertimeRequests { get; set; } = new();
    public decimal CurrentHourlyRate { get; set; }

    [BindProperty]
    public DateTime OvertimeDate { get; set; } = DateTime.Today;
    [BindProperty]
    public TimeSpan StartTime { get; set; } = new TimeSpan(17, 30, 0);
    [BindProperty]
    public TimeSpan EndTime { get; set; } = new TimeSpan(20, 30, 0);
    [BindProperty]
    public bool IsHoliday { get; set; } = false;
    [BindProperty]
    public string TaskDescription { get; set; } = string.Empty;

    public string? AlertMessage { get; set; }

    public async Task OnGetAsync()
    {
        var emp = _currentUserService.CurrentEmployee;
        if (emp != null)
        {
            CurrentHourlyRate = _payrollService.CalculateHourlyOvertimeRate(emp.BasicSalary, emp.PositionAllowance);

            OvertimeRequests = await _context.OvertimeRequests
                .Where(o => o.EmployeeId == emp.Id)
                .OrderByDescending(o => o.OvertimeDate)
                .ToListAsync();
        }
    }

    public async Task<IActionResult> OnPostSubmitOvertimeAsync()
    {
        var emp = _currentUserService.CurrentEmployee;
        if (emp == null) return RedirectToPage();

        double hours = (EndTime - StartTime).TotalHours;
        if (hours <= 0)
        {
            AlertMessage = "Jam selesai lembur harus lebih besar dari jam mulai!";
            await OnGetAsync();
            return Page();
        }

        decimal hourlyRate = _payrollService.CalculateHourlyOvertimeRate(emp.BasicSalary, emp.PositionAllowance);
        decimal estimatedPay = _payrollService.CalculateOvertimePay(hourlyRate, hours, IsHoliday);

        string prefix = $"OT-{DateTime.Today:yyyyMM}-";
        int count = await _context.OvertimeRequests.CountAsync(o => o.RequestNumber.StartsWith(prefix));
        string docNumber = $"{prefix}{(count + 1):D3}";

        var ot = new OvertimeRequest
        {
            RequestNumber = docNumber,
            EmployeeId = emp.Id,
            OvertimeDate = OvertimeDate,
            PlanStartTime = StartTime,
            PlanEndTime = EndTime,
            PlanHours = hours,
            IsHoliday = IsHoliday,
            CalculatedAmount = estimatedPay,
            TaskDescription = TaskDescription,
            Status = ApprovalStatus.PendingDeptHead,
            CreatedAt = DateTime.UtcNow
        };

        _context.OvertimeRequests.Add(ot);
        await _context.SaveChangesAsync();

        await _approvalService.CreateApprovalAsync("Overtime", ot.Id, ot.RequestNumber, emp.Id);

        AlertMessage = $"Pengajuan lembur {docNumber} ({hours} jam) berhasil dikirimkan ke atasan! Estimasi kompensasi: Rp {estimatedPay:N0}";
        await OnGetAsync();
        return Page();
    }
}
