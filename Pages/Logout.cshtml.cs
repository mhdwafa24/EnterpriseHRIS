using EnterpriseHRIS.Data;
using EnterpriseHRIS.Models;
using EnterpriseHRIS.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EnterpriseHRIS.Pages;

public class LogoutModel : PageModel
{
    private readonly AppDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public LogoutModel(AppDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<IActionResult> OnGetAsync()
    {
        var currentUsername = _currentUserService.CurrentUsername;

        try
        {
            _context.AuditLogs.Add(new AuditLog
            {
                Username = currentUsername,
                ModuleName = "Auth",
                ActionType = "Logout",
                EntityName = "User",
                Description = $"Pengguna '{currentUsername}' berhasil keluar dari sistem (Logout)."
            });
            await _context.SaveChangesAsync();
        }
        catch
        {
            // Ignore audit log error on logout
        }

        _currentUserService.ClearActiveUser();

        return RedirectToPage("/Login", new { msg = "Anda telah berhasil keluar dari sistem Enterprise HRIS." });
    }

    public async Task<IActionResult> OnPostAsync()
    {
        return await OnGetAsync();
    }
}
