using EnterpriseHRIS.Data;
using EnterpriseHRIS.Models;
using EnterpriseHRIS.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace EnterpriseHRIS.Pages.Payroll;

public class IndexModel : PageModel
{
    private readonly AppDbContext _context;
    private readonly ICurrentUserService _currentUserService;
    private readonly IPayrollService _payrollService;

    public IndexModel(AppDbContext context, ICurrentUserService currentUserService, IPayrollService payrollService)
    {
        _context = context;
        _currentUserService = currentUserService;
        _payrollService = payrollService;
    }

    public PayrollPeriod? ActivePeriod { get; set; }
    public List<PayrollCalculation> Calculations { get; set; } = new();
    public PayrollCalculation? PersonalPayslip { get; set; }
    public UserRoleType Role => _currentUserService.CurrentRole;

    public string? AlertMessage { get; set; }

    public async Task OnGetAsync()
    {
        ActivePeriod = await _context.PayrollPeriods
            .OrderByDescending(p => p.StartDate)
            .FirstOrDefaultAsync();

        var emp = _currentUserService.CurrentEmployee;
        if (ActivePeriod != null && emp != null)
        {
            PersonalPayslip = await _context.PayrollCalculations
                .Include(c => c.Employee)
                    .ThenInclude(e => e.Department)
                .Include(c => c.Employee)
                    .ThenInclude(e => e.Position)
                .FirstOrDefaultAsync(c => c.PayrollPeriodId == ActivePeriod.Id && c.EmployeeId == emp.Id);

            if (Role == UserRoleType.AdminHrd || Role == UserRoleType.Direksi || Role == UserRoleType.SuperAdmin)
            {
                Calculations = await _context.PayrollCalculations
                    .Include(c => c.Employee)
                        .ThenInclude(e => e.Department)
                    .Include(c => c.Employee)
                        .ThenInclude(e => e.Position)
                    .Where(c => c.PayrollPeriodId == ActivePeriod.Id)
                    .ToListAsync();
            }
        }
    }

    public async Task<IActionResult> OnPostProcessAllPayrollAsync()
    {
        var period = await _context.PayrollPeriods.OrderByDescending(p => p.StartDate).FirstOrDefaultAsync();
        if (period == null) return RedirectToPage();

        var employees = await _context.Employees.Where(e => e.IsActive).ToListAsync();
        foreach (var emp in employees)
        {
            await _payrollService.ProcessEmployeePayrollAsync(period.Id, emp.Id);
        }

        AlertMessage = $"Kalkulasi penggajian untuk seluruh {employees.Count} pegawai aktif pada periode {period.PeriodCode} berhasil diproses lengkap dengan PPh 21 TER dan BPJS!";
        await OnGetAsync();
        return Page();
    }

    public async Task<IActionResult> OnGetExportBcaAsync()
    {
        var period = await _context.PayrollPeriods.OrderByDescending(p => p.StartDate).FirstOrDefaultAsync();
        if (period == null) return NotFound();

        var calculations = await _context.PayrollCalculations
            .Include(c => c.Employee)
            .Where(c => c.PayrollPeriodId == period.Id)
            .ToListAsync();

        var builder = new System.Text.StringBuilder();
        builder.AppendLine("Rekening_Tujuan,Nama_Penerima,Nominal_IDR,Berita_Transfer,Email");

        foreach (var c in calculations)
        {
            builder.AppendLine($"{c.Employee.BankAccountNumber},{c.Employee.BankAccountHolder},{c.NetTakeHomePay:F0},Gaji {period.PeriodCode},{c.Employee.Email}");
        }

        byte[] bytes = System.Text.Encoding.UTF8.GetBytes(builder.ToString());
        return File(bytes, "text/csv", $"BCA_Payroll_Batch_{period.PeriodCode}.csv");
    }

    public async Task<IActionResult> OnGetExportMandiriAsync()
    {
        var period = await _context.PayrollPeriods.OrderByDescending(p => p.StartDate).FirstOrDefaultAsync();
        if (period == null) return NotFound();

        var calculations = await _context.PayrollCalculations
            .Include(c => c.Employee)
            .Where(c => c.PayrollPeriodId == period.Id)
            .ToListAsync();

        var builder = new System.Text.StringBuilder();
        builder.AppendLine("BeneficiaryAccount,BeneficiaryName,Amount,Currency,Remark,Email");

        foreach (var c in calculations)
        {
            builder.AppendLine($"{c.Employee.BankAccountNumber},{c.Employee.BankAccountHolder},{c.NetTakeHomePay:F0},IDR,Gaji {period.PeriodCode},{c.Employee.Email}");
        }

        byte[] bytes = System.Text.Encoding.UTF8.GetBytes(builder.ToString());
        return File(bytes, "text/csv", $"Mandiri_MCM_Payroll_{period.PeriodCode}.csv");
    }

    public async Task<IActionResult> OnGetExportSummaryAsync()
    {
        var period = await _context.PayrollPeriods.OrderByDescending(p => p.StartDate).FirstOrDefaultAsync();
        if (period == null) return NotFound();

        var calculations = await _context.PayrollCalculations
            .Include(c => c.Employee)
                .ThenInclude(e => e.Department)
            .Include(c => c.Employee)
                .ThenInclude(e => e.Position)
            .Where(c => c.PayrollPeriodId == period.Id)
            .ToListAsync();

        var builder = new System.Text.StringBuilder();
        builder.AppendLine("NIK,Nama,Departemen,Jabatan,Gaji_Pokok,Tunjangan_Jabatan,Tunjangan_Transport,Tunjangan_Makan,Lembur,Gross_Income,BPJS_Kes_Karyawan,BPJS_TK_JHT,BPJS_TK_JP,PPh_21_TER,Total_Potongan,Take_Home_Pay");

        foreach (var c in calculations)
        {
            builder.AppendLine($"{c.Employee.Nik},{c.Employee.FullName},{c.Employee.Department?.Name},{c.Employee.Position?.Title},{c.BasicSalary:F0},{c.PositionAllowance:F0},{c.TransportAllowance:F0},{c.MealAllowance:F0},{c.OvertimePay:F0},{c.GrossIncome:F0},{c.BpjsKesehatanEmployee:F0},{c.BpjsTkJhtEmployee:F0},{c.BpjsTkJpEmployee:F0},{c.Pph21Amount:F0},{c.TotalDeductions:F0},{c.NetTakeHomePay:F0}");
        }

        byte[] bytes = System.Text.Encoding.UTF8.GetBytes(builder.ToString());
        return File(bytes, "text/csv", $"Payroll_Rekapitulasi_Lengkap_{period.PeriodCode}.csv");
    }

    public static string ToTerbilang(decimal number)
    {
        long n = (long)Math.Floor(number);
        if (n == 0) return "Nol Rupiah";
        return (ConvertNumberToWords(n) + " Rupiah").Trim();
    }

    private static string ConvertNumberToWords(long n)
    {
        if (n < 0) return "Minus " + ConvertNumberToWords(Math.Abs(n));
        string[] satuan = { "", "Satu", "Dua", "Tiga", "Empat", "Lima", "Enam", "Tujuh", "Delapan", "Sembilan", "Sepuluh", "Sebelas" };
        if (n < 12) return satuan[n];
        if (n < 20) return ConvertNumberToWords(n - 10) + " Belas";
        if (n < 100) return (ConvertNumberToWords(n / 10) + " Puluh " + ConvertNumberToWords(n % 10)).Trim();
        if (n < 200) return ("Seratus " + ConvertNumberToWords(n - 100)).Trim();
        if (n < 1000) return (ConvertNumberToWords(n / 100) + " Ratus " + ConvertNumberToWords(n % 100)).Trim();
        if (n < 2000) return ("Seribu " + ConvertNumberToWords(n - 1000)).Trim();
        if (n < 1000000) return (ConvertNumberToWords(n / 1000) + " Ribu " + ConvertNumberToWords(n % 1000)).Trim();
        if (n < 1000000000) return (ConvertNumberToWords(n / 1000000) + " Juta " + ConvertNumberToWords(n % 1000000)).Trim();
        if (n < 1000000000000) return (ConvertNumberToWords(n / 1000000000) + " Miliar " + ConvertNumberToWords(n % 1000000000)).Trim();
        return (ConvertNumberToWords(n / 1000000000000) + " Triliun " + ConvertNumberToWords(n % 1000000000000)).Trim();
    }
}
