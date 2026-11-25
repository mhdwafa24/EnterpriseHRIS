using EnterpriseHRIS.Data;
using EnterpriseHRIS.Models;
using EnterpriseHRIS.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace EnterpriseHRIS.Pages.Notifications;

public class IndexModel : PageModel
{
    private readonly AppDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public IndexModel(AppDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public List<Notification> Notifications { get; set; } = new();
    public int UnreadCount => Notifications.Count(n => !n.IsRead);
    public string? SelectedType { get; set; }

    public async Task OnGetAsync(string? type = null)
    {
        SelectedType = type;
        var userId = _currentUserService.CurrentUserId;

        var query = _context.Notifications
            .Where(n => n.UserId == userId);

        if (!string.IsNullOrEmpty(type))
        {
            if (type == "unread")
            {
                query = query.Where(n => !n.IsRead);
            }
            else
            {
                query = query.Where(n => n.Type == type);
            }
        }

        Notifications = await query
            .OrderByDescending(n => n.CreatedAt)
            .ToListAsync();
    }

    public async Task<IActionResult> OnPostMarkAllReadAsync()
    {
        var userId = _currentUserService.CurrentUserId;
        var unreadNotifications = await _context.Notifications
            .Where(n => n.UserId == userId && !n.IsRead)
            .ToListAsync();

        foreach (var notif in unreadNotifications)
        {
            notif.IsRead = true;
            notif.ReadAt = DateTime.UtcNow;
        }

        await _context.SaveChangesAsync();
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostMarkReadAsync(Guid notificationId)
    {
        var notif = await _context.Notifications.FindAsync(notificationId);
        if (notif != null && notif.UserId == _currentUserService.CurrentUserId)
        {
            notif.IsRead = true;
            notif.ReadAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }

        return RedirectToPage();
    }
}
