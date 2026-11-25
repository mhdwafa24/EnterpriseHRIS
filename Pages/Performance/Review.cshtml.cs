using EnterpriseHRIS.Data;
using EnterpriseHRIS.Models;
using EnterpriseHRIS.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace EnterpriseHRIS.Pages.Performance;

public class ReviewModel : PageModel
{
    private readonly AppDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public ReviewModel(AppDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public List<PerformanceReview> Reviews { get; set; } = new();
    public List<Employee> TeamMembers { get; set; } = new();

    public UserRoleType CurrentRole => _currentUserService.CurrentRole;
    public bool CanReview => CurrentRole == UserRoleType.KepalaDepartemen || CurrentRole == UserRoleType.Direksi || CurrentRole == UserRoleType.AdminHrd || CurrentRole == UserRoleType.SuperAdmin;

    public string? AlertMessage { get; set; }
    public bool AlertSuccess { get; set; }

    public async Task OnGetAsync()
    {
        var currentEmp = _currentUserService.CurrentEmployee;

        if (currentEmp != null)
        {
            if (CurrentRole == UserRoleType.KepalaDepartemen)
            {
                // Kadep evaluates their department staff
                TeamMembers = await _context.Employees
                    .Where(e => e.DepartmentId == currentEmp.DepartmentId && e.Id != currentEmp.Id)
                    .OrderBy(e => e.FullName)
                    .ToListAsync();

                Reviews = await _context.PerformanceReviews
                    .Include(r => r.Reviewee)
                        .ThenInclude(e => e.Department)
                    .Include(r => r.Reviewer)
                    .Where(r => r.ReviewerId == currentEmp.Id || r.Reviewee.DepartmentId == currentEmp.DepartmentId)
                    .OrderByDescending(r => r.CreatedAt)
                    .ToListAsync();
            }
            else if (CurrentRole == UserRoleType.Direksi || CurrentRole == UserRoleType.AdminHrd || CurrentRole == UserRoleType.SuperAdmin)
            {
                // Executive / HR can review anyone
                TeamMembers = await _context.Employees
                    .Where(e => e.Id != currentEmp.Id)
                    .OrderBy(e => e.FullName)
                    .ToListAsync();

                Reviews = await _context.PerformanceReviews
                    .Include(r => r.Reviewee)
                        .ThenInclude(e => e.Department)
                    .Include(r => r.Reviewer)
                    .OrderByDescending(r => r.CreatedAt)
                    .ToListAsync();
            }
            else
            {
                // Staff view reviews where they are reviewee
                Reviews = await _context.PerformanceReviews
                    .Include(r => r.Reviewee)
                    .Include(r => r.Reviewer)
                    .Where(r => r.RevieweeId == currentEmp.Id)
                    .OrderByDescending(r => r.CreatedAt)
                    .ToListAsync();
            }
        }
    }

    public async Task<IActionResult> OnPostSubmitReviewAsync(Guid revieweeId, int periodYear, string periodHalf, decimal workQuality, decimal productivity, decimal teamwork, decimal initiative, decimal attitude, string notes, string developmentPlan)
    {
        var currentEmp = _currentUserService.CurrentEmployee;
        if (currentEmp == null || !CanReview)
        {
            AlertMessage = "Anda tidak memiliki kewenangan penilaian kinerja.";
            AlertSuccess = false;
            await OnGetAsync();
            return Page();
        }

        var review = new PerformanceReview
        {
            RevieweeId = revieweeId,
            ReviewerId = currentEmp.Id,
            PeriodYear = periodYear,
            PeriodHalf = periodHalf,
            WorkQualityScore = workQuality,
            ProductivityScore = productivity,
            TeamworkScore = teamwork,
            InitiativeScore = initiative,
            AttitudeScore = attitude,
            ReviewerNotes = notes,
            DevelopmentPlan = developmentPlan,
            Status = "Submitted",
            SubmittedAt = DateTime.UtcNow
        };

        _context.PerformanceReviews.Add(review);

        // Notify reviewee
        var targetUser = await _context.Users.FirstOrDefaultAsync(u => u.EmployeeId == revieweeId);
        if (targetUser != null)
        {
            _context.Notifications.Add(new Notification
            {
                UserId = targetUser.Id,
                Title = "Hasil Evaluasi Kinerja Baru",
                Message = $"Atasan langsung ({currentEmp.FullName}) telah mengirimkan evaluasi performa periode {periodYear} {periodHalf}.",
                Type = "Info",
                LinkUrl = "/Performance/Review",
                IsRead = false
            });
        }

        await _context.SaveChangesAsync();
        AlertMessage = "Penilaian kinerja atasan berhasil disimpan dan diterbitkan.";
        AlertSuccess = true;

        return RedirectToPage();
    }
}
