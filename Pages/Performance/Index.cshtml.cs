using EnterpriseHRIS.Data;
using EnterpriseHRIS.Models;
using EnterpriseHRIS.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace EnterpriseHRIS.Pages.Performance;

public class IndexModel : PageModel
{
    private readonly AppDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public IndexModel(AppDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public List<KpiItem> Kpis { get; set; } = new();
    public decimal TotalScore { get; set; }
    public string RatingCategory { get; set; } = "Outstanding (A)";

    public async Task OnGetAsync()
    {
        var emp = _currentUserService.CurrentEmployee;
        if (emp != null)
        {
            Kpis = await _context.KpiItems
                .Where(k => k.EmployeeId == emp.Id && k.PeriodYear == 2026)
                .ToListAsync();

            TotalScore = Kpis.Sum(k => k.Score);

            if (TotalScore >= 95m) RatingCategory = "A — Outstanding Performance";
            else if (TotalScore >= 85m) RatingCategory = "B — Exceeds Expectations";
            else if (TotalScore >= 70m) RatingCategory = "C — Meets Expectations";
            else RatingCategory = "D — Needs Improvement";
        }
    }
}
