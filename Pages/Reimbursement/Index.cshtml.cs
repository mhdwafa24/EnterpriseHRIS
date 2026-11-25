using EnterpriseHRIS.Data;
using EnterpriseHRIS.Models;
using EnterpriseHRIS.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace EnterpriseHRIS.Pages.Reimbursement;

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

    public List<ReimbursementClaim> Claims { get; set; } = new();
    public List<BusinessTrip> Trips { get; set; } = new();

    // Bind for Expense Claim
    [BindProperty]
    public string Category { get; set; } = "Transport";
    [BindProperty]
    public decimal Amount { get; set; }
    [BindProperty]
    public string ReceiptNumber { get; set; } = string.Empty;
    [BindProperty]
    public string Description { get; set; } = string.Empty;

    // Bind for Business Trip (SPPD)
    [BindProperty]
    public string DestinationCity { get; set; } = string.Empty;
    [BindProperty]
    public DateTime DepartureDate { get; set; } = DateTime.Today.AddDays(7);
    [BindProperty]
    public DateTime ReturnDate { get; set; } = DateTime.Today.AddDays(10);
    [BindProperty]
    public string Purpose { get; set; } = string.Empty;
    [BindProperty]
    public decimal EstimatedBudget { get; set; }
    [BindProperty]
    public decimal CashAdvanceRequested { get; set; }

    public string? AlertMessage { get; set; }

    public async Task OnGetAsync()
    {
        var emp = _currentUserService.CurrentEmployee;
        if (emp != null)
        {
            Claims = await _context.ReimbursementClaims
                .Include(r => r.Items)
                .Where(r => r.EmployeeId == emp.Id)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();

            Trips = await _context.BusinessTrips
                .Where(t => t.EmployeeId == emp.Id)
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();
        }
    }

    public async Task<IActionResult> OnPostSubmitClaimAsync()
    {
        var emp = _currentUserService.CurrentEmployee;
        if (emp == null) return RedirectToPage();

        if (Amount <= 0)
        {
            AlertMessage = "Nominal reimbursement harus lebih besar dari Rp 0!";
            await OnGetAsync();
            return Page();
        }

        string prefix = $"RC-{DateTime.Today:yyyyMM}-";
        int count = await _context.ReimbursementClaims.CountAsync(c => c.ClaimNumber.StartsWith(prefix));
        string docNumber = $"{prefix}{(count + 1):D3}";

        var claim = new ReimbursementClaim
        {
            ClaimNumber = docNumber,
            EmployeeId = emp.Id,
            ClaimDate = DateTime.Today,
            TotalAmount = Amount,
            ApprovedAmount = 0m,
            Status = ApprovalStatus.PendingDeptHead,
            PaymentStatus = PaymentStatus.WaitingPayment
        };

        _context.ReimbursementClaims.Add(claim);
        await _context.SaveChangesAsync();

        var item = new ReimbursementItem
        {
            ReimbursementClaimId = claim.Id,
            Category = Category,
            ReceiptNumber = ReceiptNumber,
            ReceiptDate = DateTime.Today,
            Amount = Amount,
            Description = Description
        };
        _context.ReimbursementItems.Add(item);
        await _context.SaveChangesAsync();

        await _approvalService.CreateApprovalAsync("Reimbursement", claim.Id, claim.ClaimNumber, emp.Id);

        AlertMessage = $"Klaim reimbursement {docNumber} sebesar Rp {Amount:N0} berhasil diajukan!";
        await OnGetAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostSubmitTripAsync()
    {
        var emp = _currentUserService.CurrentEmployee;
        if (emp == null) return RedirectToPage();

        string prefix = $"SPPD-{DateTime.Today:yyyyMM}-";
        int count = await _context.BusinessTrips.CountAsync(t => t.TripNumber.StartsWith(prefix));
        string docNumber = $"{prefix}{(count + 1):D3}";

        var trip = new BusinessTrip
        {
            TripNumber = docNumber,
            EmployeeId = emp.Id,
            DestinationCity = DestinationCity,
            DepartureDate = DepartureDate,
            ReturnDate = ReturnDate,
            Purpose = Purpose,
            EstimatedBudget = EstimatedBudget,
            CashAdvanceRequested = CashAdvanceRequested,
            Status = ApprovalStatus.PendingDeptHead
        };

        _context.BusinessTrips.Add(trip);
        await _context.SaveChangesAsync();

        await _approvalService.CreateApprovalAsync("BusinessTrip", trip.Id, trip.TripNumber, emp.Id);

        AlertMessage = $"Surat Perintah Perjalanan Dinas (SPPD) {docNumber} tujuan {DestinationCity} berhasil diajukan!";
        await OnGetAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostSettleTripAsync(Guid tripId, decimal actualExpenses)
    {
        var trip = await _context.BusinessTrips.FindAsync(tripId);
        if (trip != null)
        {
            trip.ActualExpenseSettled = actualExpenses;
            trip.IsSettled = true;
            await _context.SaveChangesAsync();

            var diff = actualExpenses - trip.CashAdvanceRequested;
            string resultText = diff > 0 
                ? $"Perusahaan akan mengganti kelebihan biaya sebesar Rp {diff:N0}."
                : (diff < 0 ? $"Karyawan mengembalikan sisa dana sebesar Rp {Math.Abs(diff):N0} ke kas perusahaan." : "Realisasi biaya sesuai uang muka (Nihil).");

            AlertMessage = $"Penyelesaian biaya (Settlement) SPPD {trip.TripNumber} berhasil dicatat. {resultText}";
        }

        return RedirectToPage();
    }
}
