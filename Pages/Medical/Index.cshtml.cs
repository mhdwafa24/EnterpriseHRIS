using EnterpriseHRIS.Data;
using EnterpriseHRIS.Models;
using EnterpriseHRIS.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace EnterpriseHRIS.Pages.Medical;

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

    public MedicalEntitlement? Entitlement { get; set; }
    public List<MedicalClaim> Claims { get; set; } = new();

    [BindProperty]
    public string PatientName { get; set; } = string.Empty;
    [BindProperty]
    public string PatientRelationship { get; set; } = "Diri Sendiri";
    [BindProperty]
    public ClaimCategory Category { get; set; } = ClaimCategory.RawatJalan;
    [BindProperty]
    public string HealthcareFacility { get; set; } = string.Empty;
    [BindProperty]
    public decimal ReceiptAmount { get; set; }
    [BindProperty]
    public DateTime ServiceDate { get; set; } = DateTime.Today;

    public string? AlertMessage { get; set; }
    public bool AlertSuccess { get; set; }

    public async Task OnGetAsync()
    {
        var emp = _currentUserService.CurrentEmployee;
        if (emp != null)
        {
            Entitlement = await _context.MedicalEntitlements
                .Include(m => m.MedicalPolicy)
                .FirstOrDefaultAsync(m => m.EmployeeId == emp.Id);

            Claims = await _context.MedicalClaims
                .Where(c => c.EmployeeId == emp.Id)
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();
        }
    }

    public async Task<IActionResult> OnPostSubmitClaimAsync()
    {
        var emp = _currentUserService.CurrentEmployee;
        if (emp == null) return RedirectToPage();

        if (ReceiptAmount <= 0)
        {
            AlertMessage = "Nominal kuitansi harus lebih besar dari Rp 0!";
            AlertSuccess = false;
            await OnGetAsync();
            return Page();
        }

        var entitlement = await _context.MedicalEntitlements
            .FirstOrDefaultAsync(m => m.EmployeeId == emp.Id && m.PeriodYear == ServiceDate.Year);

        if (entitlement != null && entitlement.RemainingBalance < ReceiptAmount)
        {
            AlertMessage = $"Plafon medis tidak mencukupi! Sisa saldo bersih tersedia: Rp {entitlement.RemainingBalance:N0}, nominal klaim: Rp {ReceiptAmount:N0}";
            AlertSuccess = false;
            await OnGetAsync();
            return Page();
        }

        string prefix = $"MC-{DateTime.Today:yyyyMM}-";
        int count = await _context.MedicalClaims.CountAsync(c => c.ClaimNumber.StartsWith(prefix));
        string docNumber = $"{prefix}{(count + 1):D3}";

        var claim = new MedicalClaim
        {
            ClaimNumber = docNumber,
            EmployeeId = emp.Id,
            PatientName = string.IsNullOrEmpty(PatientName) ? emp.FullName : PatientName,
            PatientRelationship = PatientRelationship,
            ServiceDate = ServiceDate,
            Category = Category,
            HealthcareFacility = HealthcareFacility,
            TotalReceiptAmount = ReceiptAmount,
            EligibleAmount = ReceiptAmount,
            ApprovedAmount = 0m,
            Status = ApprovalStatus.PendingDeptHead,
            PaymentStatus = PaymentStatus.WaitingPayment,
            CreatedAt = DateTime.UtcNow
        };

        _context.MedicalClaims.Add(claim);

        // Reserve balance to prevent simultaneous overclaim
        if (entitlement != null)
        {
            entitlement.ReservedAmount += ReceiptAmount;
        }

        await _context.SaveChangesAsync();

        await _approvalService.CreateApprovalAsync("Medical", claim.Id, claim.ClaimNumber, emp.Id);

        AlertMessage = $"Klaim medis {docNumber} sebesar Rp {ReceiptAmount:N0} berhasil diajukan dan saldo telah direservasi sementara.";
        AlertSuccess = true;

        await OnGetAsync();
        return Page();
    }
}
