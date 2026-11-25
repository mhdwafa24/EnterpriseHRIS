using EnterpriseHRIS.Data;
using EnterpriseHRIS.Models;
using EnterpriseHRIS.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace EnterpriseHRIS.Pages.Loans;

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

    public List<EmployeeLoan> Loans { get; set; } = new();

    [BindProperty]
    public decimal PrincipalAmount { get; set; }
    [BindProperty]
    public int TenorMonths { get; set; } = 3;
    [BindProperty]
    public string Reason { get; set; } = string.Empty;

    public string? AlertMessage { get; set; }

    public async Task OnGetAsync()
    {
        var emp = _currentUserService.CurrentEmployee;
        if (emp != null)
        {
            Loans = await _context.EmployeeLoans
                .Where(l => l.EmployeeId == emp.Id)
                .OrderByDescending(l => l.CreatedAt)
                .ToListAsync();
        }
    }

    public async Task<IActionResult> OnPostSubmitLoanAsync()
    {
        var emp = _currentUserService.CurrentEmployee;
        if (emp == null) return RedirectToPage();

        if (PrincipalAmount <= 0)
        {
            AlertMessage = "Nominal pinjaman harus lebih besar dari Rp 0!";
            await OnGetAsync();
            return Page();
        }

        // Check maximum loan policy: max 3x basic salary
        decimal maxAllowed = emp.BasicSalary * 3m;
        if (PrincipalAmount > maxAllowed)
        {
            AlertMessage = $"Nominal pinjaman melebihi batas kebijakan perusahaan! Batas maksimal: 3x Gaji Pokok (Rp {maxAllowed:N0}).";
            await OnGetAsync();
            return Page();
        }

        string prefix = $"LN-{DateTime.Today:yyyyMM}-";
        int count = await _context.EmployeeLoans.CountAsync(l => l.LoanNumber.StartsWith(prefix));
        string docNumber = $"{prefix}{(count + 1):D3}";

        var loan = new EmployeeLoan
        {
            LoanNumber = docNumber,
            EmployeeId = emp.Id,
            PrincipalAmount = PrincipalAmount,
            TenorMonths = TenorMonths,
            RemainingBalance = PrincipalAmount,
            Reason = Reason,
            Status = ApprovalStatus.PendingDeptHead,
            IsSettled = false,
            CreatedAt = DateTime.UtcNow
        };

        _context.EmployeeLoans.Add(loan);
        await _context.SaveChangesAsync();

        await _approvalService.CreateApprovalAsync("Loan", loan.Id, loan.LoanNumber, emp.Id);

        AlertMessage = $"Permohonan pinjaman/kasbon {docNumber} sebesar Rp {PrincipalAmount:N0} (Cicilan Rp {loan.MonthlyInstallment:N0}/bln selama {TenorMonths} bulan) berhasil diajukan!";
        await OnGetAsync();
        return Page();
    }
}
