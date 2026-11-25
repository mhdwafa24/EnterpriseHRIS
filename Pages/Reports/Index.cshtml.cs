using System.Text;
using EnterpriseHRIS.Data;
using EnterpriseHRIS.Models;
using EnterpriseHRIS.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace EnterpriseHRIS.Pages.Reports;

public class IndexModel : PageModel
{
    private readonly AppDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public IndexModel(AppDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public List<Employee> Employees { get; set; } = new();
    public List<AttendanceRecord> AttendanceRecords { get; set; } = new();
    public List<OvertimeRequest> OvertimeRequests { get; set; } = new();
    public List<PayrollCalculation> PayrollCalculations { get; set; } = new();
    public List<MedicalEntitlement> MedicalEntitlements { get; set; } = new();

    public int TotalHeadcount => Employees.Count;
    public decimal TotalPayrollExpenditure => PayrollCalculations.Sum(p => p.NetTakeHomePay);
    public decimal TotalOvertimeHours => OvertimeRequests.Sum(o => (decimal)o.PlanHours);
    public decimal TotalMedicalClaimsUsed => MedicalEntitlements.Sum(m => m.UsedAmount);

    public async Task OnGetAsync()
    {
        Employees = await _context.Employees
            .Include(e => e.Department)
            .Include(e => e.Position)
            .OrderBy(e => e.Nik)
            .ToListAsync();

        AttendanceRecords = await _context.AttendanceRecords
            .Include(a => a.Employee)
            .Include(a => a.Shift)
            .OrderByDescending(a => a.WorkDate)
            .Take(50)
            .ToListAsync();

        OvertimeRequests = await _context.OvertimeRequests
            .Include(o => o.Employee)
                .ThenInclude(e => e.Department)
            .OrderByDescending(o => o.OvertimeDate)
            .ToListAsync();

        PayrollCalculations = await _context.PayrollCalculations
            .Include(p => p.Employee)
                .ThenInclude(e => e.Department)
            .Include(p => p.PayrollPeriod)
            .OrderByDescending(p => p.BasicSalary)
            .ToListAsync();

        MedicalEntitlements = await _context.MedicalEntitlements
            .Include(m => m.Employee)
                .ThenInclude(e => e.Department)
            .Include(m => m.MedicalPolicy)
            .ToListAsync();
    }

    // CSV Exports
    public async Task<IActionResult> OnGetExportEmployeesAsync()
    {
        var emps = await _context.Employees
            .Include(e => e.Department)
            .Include(e => e.Position)
            .OrderBy(e => e.Nik)
            .ToListAsync();

        var sb = new StringBuilder();
        sb.AppendLine("NIK,Nama Lengkap,Departemen,Jabatan,Status,Pendidikan,Gaji Pokok,Status PTKP,Tgl Bergabung");
        foreach (var e in emps)
        {
            sb.AppendLine($"\"{e.Nik}\",\"{e.FullName}\",\"{e.Department.Name}\",\"{e.Position.Title}\",\"{e.EmploymentStatus}\",\"S1\",{e.BasicSalary},\"{e.TaxStatusPtkp}\",\"{e.JoinDate:yyyy-MM-dd}\"");
        }

        var bytes = Encoding.UTF8.GetBytes(sb.ToString());
        return File(bytes, "text/csv", $"HRIS_Master_Karyawan_{DateTime.Now:yyyyMMdd}.csv");
    }

    public async Task<IActionResult> OnGetExportAttendanceAsync()
    {
        var att = await _context.AttendanceRecords
            .Include(a => a.Employee)
            .Include(a => a.Shift)
            .OrderByDescending(a => a.WorkDate)
            .ToListAsync();

        var sb = new StringBuilder();
        sb.AppendLine("Tanggal,NIK,Nama Karyawan,Shift,Jam Masuk,Jam Pulang,Terlambat (Menit),Jam Kerja,WFH");
        foreach (var a in att)
        {
            sb.AppendLine($"\"{a.WorkDate:yyyy-MM-dd}\",\"{a.Employee.Nik}\",\"{a.Employee.FullName}\",\"{a.Shift.Name}\",\"{a.ClockInTime:HH:mm}\",\"{a.ClockOutTime:HH:mm}\",{a.LateMinutes},{a.WorkHours},\"{a.IsWfh}\"");
        }

        var bytes = Encoding.UTF8.GetBytes(sb.ToString());
        return File(bytes, "text/csv", $"HRIS_Rekap_Absensi_{DateTime.Now:yyyyMMdd}.csv");
    }

    public async Task<IActionResult> OnGetExportPayrollAsync()
    {
        var calcs = await _context.PayrollCalculations
            .Include(p => p.Employee)
                .ThenInclude(e => e.Department)
            .Include(p => p.PayrollPeriod)
            .ToListAsync();

        var sb = new StringBuilder();
        sb.AppendLine("Periode,NIK,Nama,Departemen,Gaji Pokok,Tunjangan,Lembur,BPJS Kes Karyawan,BPJS TK JHT,PPh 21 TER,Take Home Pay");
        foreach (var c in calcs)
        {
            var tunjangan = c.PositionAllowance + c.TransportAllowance + c.MealAllowance;
            sb.AppendLine($"\"{c.PayrollPeriod.Name}\",\"{c.Employee.Nik}\",\"{c.Employee.FullName}\",\"{c.Employee.Department.Name}\",{c.BasicSalary},{tunjangan},{c.OvertimePay},{c.BpjsKesehatanEmployee},{c.BpjsTkJhtEmployee},{c.Pph21Amount},{c.NetTakeHomePay}");
        }

        var bytes = Encoding.UTF8.GetBytes(sb.ToString());
        return File(bytes, "text/csv", $"HRIS_Rekap_Payroll_{DateTime.Now:yyyyMMdd}.csv");
    }

    public async Task<IActionResult> OnGetExportOvertimeAsync()
    {
        var ovt = await _context.OvertimeRequests
            .Include(o => o.Employee)
            .ToListAsync();

        var sb = new StringBuilder();
        sb.AppendLine("Nomor Pengajuan,NIK,Nama,Tanggal,Jam Lembur,Kategori Hari,Formula Pengali,Estimasi Upah,Status");
        foreach (var o in ovt)
        {
            sb.AppendLine($"\"{o.RequestNumber}\",\"{o.Employee.Nik}\",\"{o.Employee.FullName}\",\"{o.OvertimeDate:yyyy-MM-dd}\",{o.PlanHours},\"{(o.IsHoliday ? "Hari Libur" : "Hari Kerja")}\",{o.RateMultiplier},{o.CalculatedAmount},\"{o.Status}\"");
        }

        var bytes = Encoding.UTF8.GetBytes(sb.ToString());
        return File(bytes, "text/csv", $"HRIS_Rekap_Lembur_{DateTime.Now:yyyyMMdd}.csv");
    }

    public async Task<IActionResult> OnGetExportMedicalAsync()
    {
        var meds = await _context.MedicalEntitlements
            .Include(m => m.Employee)
            .Include(m => m.MedicalPolicy)
            .ToListAsync();

        var sb = new StringBuilder();
        sb.AppendLine("NIK,Nama Karyawan,Kebijakan Medis,Tahun Periode,Plafon Tahunan,Terpakai,Reservasi Pending,Sisa Saldo");
        foreach (var m in meds)
        {
            sb.AppendLine($"\"{m.Employee.Nik}\",\"{m.Employee.FullName}\",\"{m.MedicalPolicy.Name}\",{m.PeriodYear},{m.AnnualLimit},{m.UsedAmount},{m.ReservedAmount},{m.RemainingBalance}");
        }

        var bytes = Encoding.UTF8.GetBytes(sb.ToString());
        return File(bytes, "text/csv", $"HRIS_Rekap_Medical_{DateTime.Now:yyyyMMdd}.csv");
    }
}
