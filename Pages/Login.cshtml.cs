using EnterpriseHRIS.Data;
using EnterpriseHRIS.Models;
using EnterpriseHRIS.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace EnterpriseHRIS.Pages;

public class LoginModel : PageModel
{
    private readonly AppDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public LoginModel(AppDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    [BindProperty]
    public string UsernameOrEmail { get; set; } = string.Empty;

    [BindProperty]
    public string Password { get; set; } = string.Empty;

    [BindProperty]
    public bool RememberMe { get; set; } = true;

    public string? ReturnUrl { get; set; }
    public string? ErrorMessage { get; set; }
    public string? SuccessMessage { get; set; }
    public bool IsAlreadyLoggedIn { get; set; }
    public string? LoggedInUsername { get; set; }
    public string? LoggedInRoleName { get; set; }

    public void OnGet(string? returnUrl = null, string? msg = null)
    {
        ReturnUrl = returnUrl;
        if (!string.IsNullOrEmpty(msg))
        {
            SuccessMessage = msg;
        }

        if (_currentUserService.IsAuthenticated)
        {
            IsAlreadyLoggedIn = true;
            LoggedInUsername = _currentUserService.CurrentUsername;
            LoggedInRoleName = _currentUserService.CurrentRole.ToString();
        }
    }

    public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
    {
        ReturnUrl = returnUrl;

        if (string.IsNullOrWhiteSpace(UsernameOrEmail) || string.IsNullOrWhiteSpace(Password))
        {
            ErrorMessage = "Silakan masukkan username/email dan kata sandi Anda.";
            return Page();
        }

        var normalizedInput = UsernameOrEmail.Trim().ToLower();
        var user = await _context.Users
            .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
            .Include(u => u.Employee)
            .FirstOrDefaultAsync(u => u.Username.ToLower() == normalizedInput || u.Email.ToLower() == normalizedInput);

        if (user == null)
        {
            ErrorMessage = "Akun dengan username atau email tersebut tidak ditemukan.";
            return Page();
        }

        if (!user.IsActive)
        {
            ErrorMessage = "Akun Anda dinonaktifkan oleh Super Administrator. Hubungi HRD untuk pemulihan akses.";
            return Page();
        }

        if (!CurrentUserService.VerifyPassword(Password, user.PasswordHash))
        {
            ErrorMessage = "Kata sandi yang Anda masukkan tidak sesuai. Silakan coba lagi.";
            return Page();
        }

        // Update login timestamp
        user.LastLoginAt = DateTime.UtcNow;

        _context.AuditLogs.Add(new AuditLog
        {
            Username = user.Username,
            ModuleName = "Auth",
            ActionType = "Login",
            EntityName = "User",
            Description = $"Pengguna '{user.Username}' berhasil login ke sistem."
        });

        await _context.SaveChangesAsync();

        _currentUserService.SetActiveUser(user.Username);

        if (!string.IsNullOrEmpty(ReturnUrl) && Url.IsLocalUrl(ReturnUrl))
        {
            return Redirect(ReturnUrl);
        }

        return RedirectToPage("/Index");
    }

    public async Task<IActionResult> OnPostDemoLoginAsync(string demoUsername)
    {
        if (string.IsNullOrWhiteSpace(demoUsername))
        {
            demoUsername = "nixtio";
        }

        var user = await _context.Users
            .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
            .Include(u => u.Employee)
            .FirstOrDefaultAsync(u => u.Username.ToLower() == demoUsername.Trim().ToLower());

        if (user == null)
        {
            ErrorMessage = $"Akun demo '{demoUsername}' tidak ditemukan.";
            return Page();
        }

        if (!user.IsActive)
        {
            ErrorMessage = $"Akun demo '{demoUsername}' sedang dinonaktifkan.";
            return Page();
        }

        user.LastLoginAt = DateTime.UtcNow;

        _context.AuditLogs.Add(new AuditLog
        {
            Username = user.Username,
            ModuleName = "Auth",
            ActionType = "DemoLogin",
            EntityName = "User",
            Description = $"Login cepat simulasi role '{user.Username}'."
        });

        await _context.SaveChangesAsync();

        _currentUserService.SetActiveUser(user.Username);

        return RedirectToPage("/Index");
    }
}
