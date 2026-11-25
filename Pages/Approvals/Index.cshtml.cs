using EnterpriseHRIS.Data;
using EnterpriseHRIS.Models;
using EnterpriseHRIS.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace EnterpriseHRIS.Pages.Approvals;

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

    public List<ApprovalInstance> PendingApprovals { get; set; } = new();
    public List<ApprovalInstance> AllApprovals { get; set; } = new();
    public UserRoleType Role => _currentUserService.CurrentRole;
    public Employee? CurrentEmp => _currentUserService.CurrentEmployee;

    public string? AlertMessage { get; set; }
    public bool AlertSuccess { get; set; }

    public async Task OnGetAsync()
    {
        if (CurrentEmp != null)
        {
            PendingApprovals = await _approvalService.GetPendingApprovalsForUserAsync(CurrentEmp.Id, Role);
        }

        AllApprovals = await _approvalService.GetAllApprovalsAsync();
    }

    public async Task<IActionResult> OnPostDecideAsync(Guid instanceId, string action, string? notes)
    {
        var emp = _currentUserService.CurrentEmployee;
        if (emp == null) return RedirectToPage();

        var result = await _approvalService.ProcessActionAsync(instanceId, emp.Id, action, notes);
        AlertMessage = result.Message;
        AlertSuccess = result.Success;

        await OnGetAsync();
        return Page();
    }
}
