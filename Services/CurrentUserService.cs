using EnterpriseHRIS.Data;
using EnterpriseHRIS.Models;
using Microsoft.EntityFrameworkCore;

namespace EnterpriseHRIS.Services;

public interface ICurrentUserService
{
    Guid CurrentUserId { get; }
    string CurrentUsername { get; }
    UserRoleType CurrentRole { get; }
    Employee? CurrentEmployee { get; }
    bool IsAuthenticated { get; }
    void SetActiveUser(string username);
    void ClearActiveUser();
    List<User> GetAllUsers();
}

public class CurrentUserService : ICurrentUserService
{
    private readonly AppDbContext _context;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private const string CookieKey = "HRIS_ACTIVE_USER";

    public CurrentUserService(AppDbContext context, IHttpContextAccessor httpContextAccessor)
    {
        _context = context;
        _httpContextAccessor = httpContextAccessor;
    }

    private User GetResolvedUser()
    {
        var http = _httpContextAccessor.HttpContext;
        string? username = null;
        if (http != null && http.Request.Cookies.ContainsKey(CookieKey))
        {
            username = http.Request.Cookies[CookieKey];
        }

        if (string.IsNullOrEmpty(username))
        {
            username = "nixtio"; // Default to Nixtio (Staff / Senior Dev as in Crestio greeting!)
        }

        var user = _context.Users
            .Include(u => u.Employee)
                .ThenInclude(e => e!.Department)
            .Include(u => u.Employee)
                .ThenInclude(e => e!.Position)
            .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
            .FirstOrDefault(u => u.Username == username);

        if (user == null)
        {
            user = _context.Users
                .Include(u => u.Employee)
                .Include(u => u.UserRoles)
                    .ThenInclude(ur => ur.Role)
                .First();
        }

        return user;
    }

    public Guid CurrentUserId => GetResolvedUser().Id;

    public string CurrentUsername => GetResolvedUser().Username;

    public UserRoleType CurrentRole
    {
        get
        {
            var user = GetResolvedUser();
            var primaryRole = user.UserRoles.OrderByDescending(r => r.Role.HierarchyLevel).FirstOrDefault();
            return primaryRole?.Role.RoleType ?? UserRoleType.Staff;
        }
    }

    public Employee? CurrentEmployee => GetResolvedUser().Employee;

    public bool IsAuthenticated
    {
        get
        {
            var http = _httpContextAccessor.HttpContext;
            return http != null && 
                   http.Request.Cookies.ContainsKey(CookieKey) && 
                   !string.IsNullOrWhiteSpace(http.Request.Cookies[CookieKey]);
        }
    }

    public void SetActiveUser(string username)
    {
        var http = _httpContextAccessor.HttpContext;
        if (http != null)
        {
            http.Response.Cookies.Append(CookieKey, username, new CookieOptions
            {
                Expires = DateTimeOffset.UtcNow.AddDays(7),
                Path = "/"
            });
        }
    }

    public void ClearActiveUser()
    {
        var http = _httpContextAccessor.HttpContext;
        if (http != null)
        {
            http.Response.Cookies.Delete(CookieKey);
        }
    }

    public static string HashPassword(string password)
    {
        using var sha256 = System.Security.Cryptography.SHA256.Create();
        var bytes = System.Text.Encoding.UTF8.GetBytes(password);
        var hash = sha256.ComputeHash(bytes);
        return Convert.ToHexString(hash).ToLowerInvariant();
    }

    public static bool VerifyPassword(string inputPassword, string storedHash)
    {
        if (string.IsNullOrWhiteSpace(storedHash)) return false;

        // Support demo passwords for initial seeded accounts
        if (storedHash == "hashed_password_enterprise" || storedHash == "hashed_enterprise_reset_2026")
        {
            if (inputPassword == "password123" || inputPassword == "admin123" || inputPassword == "enterprise2026" || inputPassword == "123456")
                return true;
        }

        var inputHash = HashPassword(inputPassword);
        return string.Equals(inputHash, storedHash, StringComparison.OrdinalIgnoreCase);
    }

    public List<User> GetAllUsers()
    {
        return _context.Users
            .Include(u => u.Employee)
                .ThenInclude(e => e!.Department)
            .Include(u => u.Employee)
                .ThenInclude(e => e!.Position)
            .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
            .ToList();
    }
}
