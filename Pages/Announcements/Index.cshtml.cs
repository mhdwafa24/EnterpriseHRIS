using EnterpriseHRIS.Data;
using EnterpriseHRIS.Models;
using EnterpriseHRIS.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace EnterpriseHRIS.Pages.Announcements;

public class IndexModel : PageModel
{
    private readonly AppDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public IndexModel(AppDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public List<Announcement> Announcements { get; set; } = new();
    public UserRoleType CurrentRole => _currentUserService.CurrentRole;
    public bool CanCreateAnnouncement => CurrentRole == UserRoleType.AdminHrd || CurrentRole == UserRoleType.Direksi || CurrentRole == UserRoleType.SuperAdmin;

    public string? AlertMessage { get; set; }
    public bool AlertSuccess { get; set; }

    public async Task OnGetAsync()
    {
        Announcements = await _context.Announcements
            .Include(a => a.Author)
                .ThenInclude(e => e.Department)
            .OrderByDescending(a => a.PublishedAt)
            .ToListAsync();
    }

    public async Task<IActionResult> OnPostCreateAsync(string title, string category, string priority, string content)
    {
        if (!CanCreateAnnouncement)
        {
            AlertMessage = "Anda tidak memiliki wewenang untuk menyiarkan pengumuman resmi perusahaan.";
            AlertSuccess = false;
            await OnGetAsync();
            return Page();
        }

        var currentEmp = _currentUserService.CurrentEmployee;
        if (currentEmp == null)
        {
            AlertMessage = "Akun Anda belum terhubung dengan data karyawan.";
            AlertSuccess = false;
            await OnGetAsync();
            return Page();
        }

        var announcement = new Announcement
        {
            Title = title,
            Category = category,
            Priority = priority,
            Content = content,
            AuthorId = currentEmp.Id,
            PublishedAt = DateTime.UtcNow,
            IsActive = true
        };

        _context.Announcements.Add(announcement);

        // Notify all users
        var allUsers = await _context.Users.Where(u => u.IsActive).ToListAsync();
        foreach (var u in allUsers)
        {
            _context.Notifications.Add(new Notification
            {
                UserId = u.Id,
                Title = $"Pengumuman Baru: {title}",
                Message = content.Length > 120 ? content.Substring(0, 117) + "..." : content,
                Type = priority == "Mendesak" ? "Warning" : "Info",
                LinkUrl = "/Announcements",
                IsRead = false
            });
        }

        await _context.SaveChangesAsync();
        AlertMessage = "Pengumuman resmi perusahaan berhasil disiarkan kepada seluruh karyawan.";
        AlertSuccess = true;

        return RedirectToPage();
    }
}
