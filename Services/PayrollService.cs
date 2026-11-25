using EnterpriseHRIS.Data;
using EnterpriseHRIS.Models;
using Microsoft.EntityFrameworkCore;

namespace EnterpriseHRIS.Services;

public interface IPayrollService
{
    (decimal Rate, decimal Amount) CalculatePph21Ter(decimal grossIncome, string taxStatusPtkp);
    (decimal Emp, decimal Comp) CalculateBpjsKesehatan(decimal baseSalary);
    (decimal JhtEmp, decimal JhtComp, decimal JpEmp, decimal JpComp, decimal JkkComp, decimal JkmComp) CalculateBpjsTk(decimal baseSalary);
    decimal CalculateHourlyOvertimeRate(decimal basicSalary, decimal fixedAllowance);
    decimal CalculateOvertimePay(decimal hourlyRate, double hours, bool isHoliday);
    Task<PayrollCalculation> ProcessEmployeePayrollAsync(Guid periodId, Guid employeeId);
}

public class PayrollService : IPayrollService
{
    private readonly AppDbContext _context;

    public PayrollService(AppDbContext context)
    {
        _context = context;
    }

    public (decimal Rate, decimal Amount) CalculatePph21Ter(decimal grossIncome, string taxStatusPtkp)
    {
        // PP 58/2023 TER Categories:
        // Kategori A: TK/0 (54jt), TK/1 (58.5jt), K/0 (58.5jt)
        // Kategori B: TK/2, TK/3, K/1, K/2
        // Kategori C: K/3
        string category = "A";
        taxStatusPtkp = taxStatusPtkp.ToUpper().Trim();
        if (taxStatusPtkp is "TK/2" or "TK/3" or "K/1" or "K/2")
            category = "B";
        else if (taxStatusPtkp is "K/3")
            category = "C";

        decimal rate = 0m;
        if (category == "A")
        {
            if (grossIncome <= 5400000) rate = 0.0m;
            else if (grossIncome <= 5650000) rate = 0.25m;
            else if (grossIncome <= 5950000) rate = 0.5m;
            else if (grossIncome <= 6300000) rate = 0.75m;
            else if (grossIncome <= 6750000) rate = 1.0m;
            else if (grossIncome <= 7500000) rate = 1.25m;
            else if (grossIncome <= 8550000) rate = 1.5m;
            else if (grossIncome <= 9650000) rate = 1.75m;
            else if (grossIncome <= 10050000) rate = 2.0m;
            else if (grossIncome <= 10350000) rate = 2.25m;
            else if (grossIncome <= 10700000) rate = 2.5m;
            else if (grossIncome <= 11050000) rate = 3.0m;
            else if (grossIncome <= 11600000) rate = 3.5m;
            else if (grossIncome <= 12500000) rate = 4.0m;
            else if (grossIncome <= 13750000) rate = 5.0m;
            else if (grossIncome <= 15100000) rate = 6.0m;
            else if (grossIncome <= 16950000) rate = 7.0m;
            else if (grossIncome <= 19750000) rate = 8.0m;
            else if (grossIncome <= 24150000) rate = 9.0m;
            else if (grossIncome <= 26450000) rate = 10.0m;
            else if (grossIncome <= 28000000) rate = 11.0m;
            else if (grossIncome <= 30050000) rate = 12.0m;
            else if (grossIncome <= 32400000) rate = 13.0m;
            else if (grossIncome <= 35400000) rate = 14.0m;
            else if (grossIncome <= 39100000) rate = 15.0m;
            else if (grossIncome <= 43850000) rate = 16.0m;
            else if (grossIncome <= 47800000) rate = 17.0m;
            else if (grossIncome <= 51400000) rate = 18.0m;
            else if (grossIncome <= 56300000) rate = 19.0m;
            else if (grossIncome <= 62200000) rate = 20.0m;
            else if (grossIncome <= 68600000) rate = 21.0m;
            else if (grossIncome <= 77500000) rate = 22.0m;
            else if (grossIncome <= 89000000) rate = 23.0m;
            else if (grossIncome <= 103000000) rate = 24.0m;
            else rate = 25.0m;
        }
        else if (category == "B")
        {
            if (grossIncome <= 6200000) rate = 0.0m;
            else if (grossIncome <= 6500000) rate = 0.25m;
            else if (grossIncome <= 6850000) rate = 0.5m;
            else if (grossIncome <= 7300000) rate = 0.75m;
            else if (grossIncome <= 9200000) rate = 1.0m;
            else if (grossIncome <= 10750000) rate = 1.5m;
            else if (grossIncome <= 11250000) rate = 2.0m;
            else if (grossIncome <= 11600000) rate = 2.5m;
            else if (grossIncome <= 12600000) rate = 3.0m;
            else if (grossIncome <= 13600000) rate = 4.0m;
            else if (grossIncome <= 14950000) rate = 5.0m;
            else if (grossIncome <= 16400000) rate = 6.0m;
            else if (grossIncome <= 18450000) rate = 7.0m;
            else if (grossIncome <= 21850000) rate = 8.0m;
            else if (grossIncome <= 26000000) rate = 9.0m;
            else if (grossIncome <= 27700000) rate = 10.0m;
            else if (grossIncome <= 29350000) rate = 11.0m;
            else if (grossIncome <= 31450000) rate = 12.0m;
            else if (grossIncome <= 33950000) rate = 13.0m;
            else if (grossIncome <= 37100000) rate = 14.0m;
            else if (grossIncome <= 41100000) rate = 15.0m;
            else rate = 16.0m;
        }
        else // Category C
        {
            if (grossIncome <= 6600000) rate = 0.0m;
            else if (grossIncome <= 6950000) rate = 0.25m;
            else if (grossIncome <= 7350000) rate = 0.5m;
            else if (grossIncome <= 7800000) rate = 0.75m;
            else if (grossIncome <= 8850000) rate = 1.0m;
            else if (grossIncome <= 9800000) rate = 1.25m;
            else if (grossIncome <= 10950000) rate = 1.5m;
            else if (grossIncome <= 11200000) rate = 1.75m;
            else if (grossIncome <= 12050000) rate = 2.0m;
            else if (grossIncome <= 12950000) rate = 3.0m;
            else if (grossIncome <= 14150000) rate = 4.0m;
            else if (grossIncome <= 15550000) rate = 5.0m;
            else if (grossIncome <= 17050000) rate = 6.0m;
            else if (grossIncome <= 19500000) rate = 7.0m;
            else if (grossIncome <= 22700000) rate = 8.0m;
            else rate = 9.0m;
        }

        decimal pphAmount = Math.Round(grossIncome * (rate / 100m), 0);
        return (rate, pphAmount);
    }

    public (decimal Emp, decimal Comp) CalculateBpjsKesehatan(decimal baseSalary)
    {
        // Max cap ceiling: Rp 12.000.000
        decimal capped = Math.Min(baseSalary, 12000000m);
        decimal emp = Math.Round(capped * 0.01m, 0); // 1%
        decimal comp = Math.Round(capped * 0.04m, 0); // 4%
        return (emp, comp);
    }

    public (decimal JhtEmp, decimal JhtComp, decimal JpEmp, decimal JpComp, decimal JkkComp, decimal JkmComp) CalculateBpjsTk(decimal baseSalary)
    {
        // JHT: 2% Emp, 3.7% Comp (no cap)
        decimal jhtEmp = Math.Round(baseSalary * 0.02m, 0);
        decimal jhtComp = Math.Round(baseSalary * 0.037m, 0);

        // JP: 1% Emp, 2% Comp (Cap: Rp 10.042.300)
        decimal jpCap = Math.Min(baseSalary, 10042300m);
        decimal jpEmp = Math.Round(jpCap * 0.01m, 0);
        decimal jpComp = Math.Round(jpCap * 0.02m, 0);

        // JKK: 0.24% Comp, JKM: 0.3% Comp
        decimal jkkComp = Math.Round(baseSalary * 0.0024m, 0);
        decimal jkmComp = Math.Round(baseSalary * 0.003m, 0);

        return (jhtEmp, jhtComp, jpEmp, jpComp, jkkComp, jkmComp);
    }

    public decimal CalculateHourlyOvertimeRate(decimal basicSalary, decimal fixedAllowance)
    {
        // Kepmenaker 102/2004: 1/173 x (Gaji Pokok + Tunjangan Tetap)
        return Math.Round((basicSalary + fixedAllowance) / 173m, 2);
    }

    public decimal CalculateOvertimePay(decimal hourlyRate, double hours, bool isHoliday)
    {
        if (hours <= 0) return 0m;
        decimal total = 0m;

        if (!isHoliday)
        {
            // First hour: 1.5x, Next hours: 2.0x
            double firstHour = Math.Min(1.0, hours);
            double remaining = Math.Max(0.0, hours - 1.0);
            total = (decimal)firstHour * 1.5m * hourlyRate + (decimal)remaining * 2.0m * hourlyRate;
        }
        else
        {
            // Holiday: 7 hours @ 2x, 8th hour @ 3x, 9th+ hour @ 4x
            double first7 = Math.Min(7.0, hours);
            double hour8 = (hours > 7.0) ? Math.Min(1.0, hours - 7.0) : 0.0;
            double hour9Plus = (hours > 8.0) ? (hours - 8.0) : 0.0;

            total = (decimal)first7 * 2.0m * hourlyRate
                  + (decimal)hour8 * 3.0m * hourlyRate
                  + (decimal)hour9Plus * 4.0m * hourlyRate;
        }

        return Math.Round(total, 0);
    }

    public async Task<PayrollCalculation> ProcessEmployeePayrollAsync(Guid periodId, Guid employeeId)
    {
        var period = await _context.PayrollPeriods.FindAsync(periodId);
        var emp = await _context.Employees
            .Include(e => e.Department)
            .Include(e => e.Position)
            .FirstOrDefaultAsync(e => e.Id == employeeId);

        if (period == null || emp == null)
            throw new InvalidOperationException("Period or Employee not found.");

        // Calculate Overtime in period
        var approvedOt = await _context.OvertimeRequests
            .Where(o => o.EmployeeId == employeeId && o.Status == ApprovalStatus.Approved && o.OvertimeDate >= period.StartDate && o.OvertimeDate <= period.EndDate)
            .ToListAsync();

        decimal hourlyRate = CalculateHourlyOvertimeRate(emp.BasicSalary, emp.PositionAllowance);
        decimal otPay = 0m;
        foreach (var ot in approvedOt)
        {
            double hrs = ot.ActualHours ?? ot.PlanHours;
            otPay += CalculateOvertimePay(hourlyRate, hrs, ot.IsHoliday);
        }

        // Active Loan installment
        var activeLoan = await _context.EmployeeLoans
            .FirstOrDefaultAsync(l => l.EmployeeId == employeeId && l.Status == ApprovalStatus.Approved && !l.IsSettled);

        decimal loanDeduction = activeLoan?.MonthlyInstallment ?? 0m;

        // Gross Income
        decimal gross = emp.BasicSalary + emp.PositionAllowance + emp.TransportAllowance + emp.MealAllowance + otPay;

        // BPJS
        var (kesEmp, kesComp) = CalculateBpjsKesehatan(emp.BasicSalary);
        var (jhtEmp, jhtComp, jpEmp, jpComp, jkkComp, jkmComp) = CalculateBpjsTk(emp.BasicSalary);

        // PPh 21 TER
        var (terRate, pphAmount) = CalculatePph21Ter(gross, emp.TaxStatusPtkp);

        var calc = new PayrollCalculation
        {
            PayrollPeriodId = periodId,
            EmployeeId = employeeId,
            BasicSalary = emp.BasicSalary,
            PositionAllowance = emp.PositionAllowance,
            TransportAllowance = emp.TransportAllowance,
            MealAllowance = emp.MealAllowance,
            OvertimePay = otPay,
            ReimbursementPay = 0m,
            BpjsKesehatanEmployee = kesEmp,
            BpjsKesehatanCompany = kesComp,
            BpjsTkJhtEmployee = jhtEmp,
            BpjsTkJhtCompany = jhtComp,
            BpjsTkJpEmployee = jpEmp,
            BpjsTkJpCompany = jpComp,
            BpjsTkJkkCompany = jkkComp,
            BpjsTkJkmCompany = jkmComp,
            Pph21Rate = terRate,
            Pph21Amount = pphAmount,
            LoanDeduction = loanDeduction,
            AbsenceDeduction = 0m,
            IsFinalized = false
        };

        var existing = await _context.PayrollCalculations
            .FirstOrDefaultAsync(c => c.PayrollPeriodId == periodId && c.EmployeeId == employeeId);

        if (existing != null)
        {
            _context.PayrollCalculations.Remove(existing);
        }

        _context.PayrollCalculations.Add(calc);
        await _context.SaveChangesAsync();

        return calc;
    }
}
