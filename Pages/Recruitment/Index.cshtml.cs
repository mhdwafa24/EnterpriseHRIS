using EnterpriseHRIS.Data;
using EnterpriseHRIS.Models;
using EnterpriseHRIS.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace EnterpriseHRIS.Pages.Recruitment;

public class IndexModel : PageModel
{
    private readonly AppDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public IndexModel(AppDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public List<Candidate> Candidates { get; set; } = new();
    public List<OnboardingTaskItem> OnboardingTasks { get; set; } = new();
    public int OnboardingPercentage { get; set; }

    public async Task OnGetAsync()
    {
        Candidates = await _context.Candidates.OrderByDescending(c => c.AppliedDate).ToListAsync();

        var emp = _currentUserService.CurrentEmployee;
        if (emp != null)
        {
            OnboardingTasks = await _context.OnboardingTaskItems
                .Where(t => t.EmployeeId == emp.Id)
                .OrderBy(t => t.SortOrder)
                .ToListAsync();

            if (OnboardingTasks.Any())
            {
                int completed = OnboardingTasks.Count(t => t.IsCompleted);
                OnboardingPercentage = (completed * 100) / OnboardingTasks.Count;
            }
        }
    }

    public async Task<IActionResult> OnPostToggleTaskAsync(Guid taskId)
    {
        var task = await _context.OnboardingTaskItems.FindAsync(taskId);
        if (task != null)
        {
            task.IsCompleted = !task.IsCompleted;
            task.CompletedAt = task.IsCompleted ? DateTime.UtcNow : null;
            await _context.SaveChangesAsync();
        }

        return RedirectToPage();
    }
}
