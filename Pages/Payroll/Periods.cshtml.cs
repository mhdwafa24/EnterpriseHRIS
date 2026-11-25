using EnterpriseHRIS.Data;
using EnterpriseHRIS.Models;
using EnterpriseHRIS.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace EnterpriseHRIS.Pages.Payroll;

public class PeriodsModel : PageModel
{
    private readonly AppDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public PeriodsModel(AppDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public List<PayrollPeriod> Periods { get; set; } = new();
    public UserRoleType CurrentRole => _currentUserService.CurrentRole;
    public bool CanManagePeriod => CurrentRole == UserRoleType.AdminHrd || CurrentRole == UserRoleType.Direksi || CurrentRole == UserRoleType.SuperAdmin;

    public string? AlertMessage { get; set; }
    public bool AlertSuccess { get; set; }

    public async Task OnGetAsync()
    {
        Periods = await _context.PayrollPeriods
            .Include(p => p.Calculations)
            .OrderByDescending(p => p.StartDate)
            .ToListAsync();
    }

    public async Task<IActionResult> OnPostCreateAsync(string periodCode, string periodName, DateTime startDate, DateTime endDate, DateTime cutOffDate, DateTime paymentDate)
    {
        if (!CanManagePeriod)
        {
            AlertMessage = "Anda tidak memiliki kewenangan membuka periode penggajian baru.";
            AlertSuccess = false;
            await OnGetAsync();
            return Page();
        }

        if (await _context.PayrollPeriods.AnyAsync(p => p.PeriodCode == periodCode))
        {
            AlertMessage = $"Kode periode '{periodCode}' sudah ada di database.";
            AlertSuccess = false;
            await OnGetAsync();
            return Page();
        }

        var period = new PayrollPeriod
        {
            PeriodCode = periodCode,
            Name = periodName,
            StartDate = startDate,
            EndDate = endDate,
            CutOffDate = cutOffDate,
            PaymentDate = paymentDate,
            IsLocked = false
        };

        _context.PayrollPeriods.Add(period);
        await _context.SaveChangesAsync();

        AlertMessage = $"Periode penggajian '{periodName}' ({periodCode}) berhasil dibuka.";
        AlertSuccess = true;

        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostToggleLockAsync(Guid periodId)
    {
        if (CurrentRole != UserRoleType.Direksi && CurrentRole != UserRoleType.AdminHrd && CurrentRole != UserRoleType.SuperAdmin)
        {
            AlertMessage = "Hanya Direksi atau Admin HRD yang dapat mengunci periode penggajian.";
            AlertSuccess = false;
            await OnGetAsync();
            return Page();
        }

        var period = await _context.PayrollPeriods.FindAsync(periodId);
        if (period != null)
        {
            period.IsLocked = !period.IsLocked;
            _context.AuditLogs.Add(new AuditLog
            {
                Username = _currentUserService.CurrentUsername,
                ModuleName = "Payroll",
                ActionType = "TogglePeriodLock",
                EntityName = "PayrollPeriod",
                Description = $"Payroll period '{period.PeriodCode}' locked status set to {period.IsLocked}."
            });
            await _context.SaveChangesAsync();
            AlertMessage = $"Status penguncian periode '{period.Name}' berhasil diubah menjadi {(period.IsLocked ? "TERKUNCI (FINAL)" : "DIBUKA KEMBALI")}.";
            AlertSuccess = true;
        }

        return RedirectToPage();
    }
}
