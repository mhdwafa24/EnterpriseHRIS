using EnterpriseHRIS.Data;
using EnterpriseHRIS.Models;
using EnterpriseHRIS.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace EnterpriseHRIS.Pages.Admin;

public class IndexModel : PageModel
{
    private readonly AppDbContext _context;
    private readonly ICurrentUserService _currentUserService;
    private readonly ISystemQaService _systemQaService;

    public IndexModel(AppDbContext context, ICurrentUserService currentUserService, ISystemQaService systemQaService)
    {
        _context = context;
        _currentUserService = currentUserService;
        _systemQaService = systemQaService;
    }

    public List<User> Users { get; set; } = new();
    public List<Role> Roles { get; set; } = new();
    public List<AuditLog> AuditLogs { get; set; } = new();
    public List<Delegation> Delegations { get; set; } = new();
    public List<Employee> Employees { get; set; } = new();
    public List<TestResultItem> QaTestResults { get; set; } = new();
    public bool HasRunQa { get; set; }

    public int TotalUsers { get; set; }
    public int ActiveUsers { get; set; }
    public int TotalEmployees { get; set; }
    public string DatabaseFileStatus { get; set; } = "Online (enterprise_hris.db)";
    public long DatabaseSizeBytes { get; set; }

    public string ActiveTab { get; set; } = "users";
    public string? SelectedModule { get; set; }
    public string? SearchUser { get; set; }
    public string? RoleFilter { get; set; }
    public string? StatusFilter { get; set; }
    public string? AlertMessage { get; set; }
    public bool AlertSuccess { get; set; }
    public Dictionary<Guid, int> RoleUserCounts { get; set; } = new();

    public async Task OnGetAsync(string? moduleFilter = null, string? searchUser = null, string? roleFilter = null, string? statusFilter = null, string? activeTab = null)
    {
        SelectedModule = moduleFilter;
        SearchUser = searchUser;
        RoleFilter = roleFilter;
        StatusFilter = statusFilter;
        if (!string.IsNullOrEmpty(activeTab))
        {
            ActiveTab = activeTab;
        }

        if (TempData["AlertMessage"] != null)
        {
            AlertMessage = TempData["AlertMessage"]?.ToString();
            AlertSuccess = TempData["AlertSuccess"] is bool b && b;
        }

        var allUsersQuery = _context.Users
            .Include(u => u.Employee)
                .ThenInclude(e => e!.Department)
            .Include(u => u.Employee)
                .ThenInclude(e => e!.Position)
            .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
            .AsQueryable();

        var allUsersList = await allUsersQuery.ToListAsync();
        TotalUsers = allUsersList.Count;
        ActiveUsers = allUsersList.Count(u => u.IsActive);

        // Apply filters
        var filteredUsers = allUsersList.AsEnumerable();
        if (!string.IsNullOrWhiteSpace(searchUser))
        {
            var q = searchUser.Trim().ToLower();
            filteredUsers = filteredUsers.Where(u =>
                u.Username.ToLower().Contains(q) ||
                u.Email.ToLower().Contains(q) ||
                (u.Employee != null && (u.Employee.FullName.ToLower().Contains(q) || u.Employee.Nik.ToLower().Contains(q)))
            );
        }

        if (!string.IsNullOrWhiteSpace(roleFilter) && Guid.TryParse(roleFilter, out var rFilterId))
        {
            filteredUsers = filteredUsers.Where(u => u.UserRoles.Any(ur => ur.RoleId == rFilterId));
        }

        if (!string.IsNullOrWhiteSpace(statusFilter))
        {
            if (statusFilter == "active") filteredUsers = filteredUsers.Where(u => u.IsActive);
            else if (statusFilter == "inactive") filteredUsers = filteredUsers.Where(u => !u.IsActive);
        }

        Users = filteredUsers.OrderBy(u => u.Username).ToList();

        Roles = await _context.Roles.OrderBy(r => r.HierarchyLevel).ToListAsync();
        Employees = await _context.Employees
            .Include(e => e.Position)
            .Include(e => e.Department)
            .OrderBy(e => e.FullName)
            .ToListAsync();
        TotalEmployees = Employees.Count;

        // Count users per role
        foreach (var r in Roles)
        {
            RoleUserCounts[r.Id] = await _context.UserRoles.CountAsync(ur => ur.RoleId == r.Id);
        }

        var auditQuery = _context.AuditLogs.AsQueryable();
        if (!string.IsNullOrEmpty(moduleFilter))
        {
            auditQuery = auditQuery.Where(a => a.ModuleName == moduleFilter);
        }
        AuditLogs = await auditQuery.OrderByDescending(a => a.Timestamp).Take(30).ToListAsync();

        Delegations = await _context.Delegations
            .Include(d => d.Delegator)
            .Include(d => d.Delegatee)
            .OrderByDescending(d => d.StartDate)
            .ToListAsync();

        try
        {
            var dbPath = Path.Combine(Directory.GetCurrentDirectory(), "enterprise_hris.db");
            if (System.IO.File.Exists(dbPath))
            {
                var fileInfo = new FileInfo(dbPath);
                DatabaseSizeBytes = fileInfo.Length;
                DatabaseFileStatus = $"Online — SQLite File ({DatabaseSizeBytes / 1024} KB)";
            }
        }
        catch
        {
            DatabaseFileStatus = "Online (SQLite)";
        }
    }

    #region User CRUD Handlers

    public async Task<IActionResult> OnPostCreateUserAsync(string username, string email, string password, Guid? employeeId, Guid roleId, bool isActive = true)
    {
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(email))
        {
            TempData["AlertMessage"] = "Username dan Email wajib diisi.";
            TempData["AlertSuccess"] = false;
            return RedirectToPage(new { activeTab = "users" });
        }

        var normUsername = username.Trim().ToLower();
        var normEmail = email.Trim().ToLower();

        if (await _context.Users.AnyAsync(u => u.Username.ToLower() == normUsername))
        {
            TempData["AlertMessage"] = $"Username '{username}' sudah terdaftar. Silakan pilih username lain.";
            TempData["AlertSuccess"] = false;
            return RedirectToPage(new { activeTab = "users" });
        }

        if (await _context.Users.AnyAsync(u => u.Email.ToLower() == normEmail))
        {
            TempData["AlertMessage"] = $"Email '{email}' sudah digunakan oleh akun lain.";
            TempData["AlertSuccess"] = false;
            return RedirectToPage(new { activeTab = "users" });
        }

        var pwd = string.IsNullOrWhiteSpace(password) ? "password123" : password.Trim();
        var newUser = new User
        {
            Username = normUsername,
            Email = normEmail,
            PasswordHash = CurrentUserService.HashPassword(pwd),
            EmployeeId = employeeId,
            IsActive = isActive,
            CreatedAt = DateTime.UtcNow
        };

        _context.Users.Add(newUser);

        var targetRole = await _context.Roles.FindAsync(roleId);
        if (targetRole != null)
        {
            _context.UserRoles.Add(new UserRole
            {
                UserId = newUser.Id,
                RoleId = roleId
            });
        }

        _context.AuditLogs.Add(new AuditLog
        {
            Username = _currentUserService.CurrentUsername,
            ModuleName = "Security",
            ActionType = "CreateUser",
            EntityName = "User",
            Description = $"Mendaftarkan akun pengguna baru '{newUser.Username}' ({newUser.Email}) dengan role '{(targetRole?.Name ?? "-")}'."
        });

        await _context.SaveChangesAsync();

        TempData["AlertMessage"] = $"Pengguna baru '{newUser.Username}' berhasil dibuat dengan password awal.";
        TempData["AlertSuccess"] = true;
        return RedirectToPage(new { activeTab = "users" });
    }

    public async Task<IActionResult> OnPostUpdateUserAsync(Guid userId, string email, Guid? employeeId, Guid roleId, bool isActive, string? newPassword)
    {
        var user = await _context.Users.Include(u => u.UserRoles).FirstOrDefaultAsync(u => u.Id == userId);
        if (user == null)
        {
            TempData["AlertMessage"] = "Pengguna tidak ditemukan.";
            TempData["AlertSuccess"] = false;
            return RedirectToPage(new { activeTab = "users" });
        }

        user.Email = email.Trim().ToLower();
        user.EmployeeId = employeeId;
        user.IsActive = isActive;

        if (!string.IsNullOrWhiteSpace(newPassword))
        {
            user.PasswordHash = CurrentUserService.HashPassword(newPassword.Trim());
        }

        // Update role
        var currentUr = user.UserRoles.FirstOrDefault();
        if (currentUr != null && currentUr.RoleId != roleId)
        {
            _context.UserRoles.Remove(currentUr);
            _context.UserRoles.Add(new UserRole { UserId = user.Id, RoleId = roleId });
        }
        else if (currentUr == null)
        {
            _context.UserRoles.Add(new UserRole { UserId = user.Id, RoleId = roleId });
        }

        _context.AuditLogs.Add(new AuditLog
        {
            Username = _currentUserService.CurrentUsername,
            ModuleName = "Security",
            ActionType = "UpdateUser",
            EntityName = "User",
            Description = $"Memperbarui data profil, status, dan role akun pengguna '{user.Username}'."
        });

        await _context.SaveChangesAsync();

        TempData["AlertMessage"] = $"Data akun pengguna '{user.Username}' berhasil diperbarui.";
        TempData["AlertSuccess"] = true;
        return RedirectToPage(new { activeTab = "users" });
    }

    public async Task<IActionResult> OnPostDeleteUserAsync(Guid userId)
    {
        var user = await _context.Users.Include(u => u.UserRoles).FirstOrDefaultAsync(u => u.Id == userId);
        if (user == null)
        {
            TempData["AlertMessage"] = "Pengguna tidak ditemukan.";
            TempData["AlertSuccess"] = false;
            return RedirectToPage(new { activeTab = "users" });
        }

        // Anti-Lockout Checks
        if (user.Username.Equals(_currentUserService.CurrentUsername, StringComparison.OrdinalIgnoreCase))
        {
            TempData["AlertMessage"] = "Kebijakan Keamanan Anti-Lockout: Anda dilarang menghapus akun Anda sendiri yang sedang aktif digunakan!";
            TempData["AlertSuccess"] = false;
            return RedirectToPage(new { activeTab = "users" });
        }

        if (user.Username.Equals("admin", StringComparison.OrdinalIgnoreCase))
        {
            TempData["AlertMessage"] = "Kebijakan Keamanan: Akun root 'admin' (Super Administrator Utama) dilindungi dan tidak dapat dihapus!";
            TempData["AlertSuccess"] = false;
            return RedirectToPage(new { activeTab = "users" });
        }

        _context.UserRoles.RemoveRange(user.UserRoles);
        _context.Users.Remove(user);

        _context.AuditLogs.Add(new AuditLog
        {
            Username = _currentUserService.CurrentUsername,
            ModuleName = "Security",
            ActionType = "DeleteUser",
            EntityName = "User",
            Description = $"Menghapus permanen akun pengguna '{user.Username}' ({user.Email})."
        });

        await _context.SaveChangesAsync();

        TempData["AlertMessage"] = $"Akun pengguna '{user.Username}' berhasil dihapus secara permanen.";
        TempData["AlertSuccess"] = true;
        return RedirectToPage(new { activeTab = "users" });
    }

    public async Task<IActionResult> OnPostToggleUserActiveAsync(Guid userId)
    {
        var user = await _context.Users.FindAsync(userId);
        if (user != null)
        {
            if (user.Username.Equals(_currentUserService.CurrentUsername, StringComparison.OrdinalIgnoreCase))
            {
                TempData["AlertMessage"] = "Anda tidak dapat menonaktifkan akun Anda sendiri yang sedang aktif!";
                TempData["AlertSuccess"] = false;
                return RedirectToPage(new { activeTab = "users" });
            }

            user.IsActive = !user.IsActive;
            _context.AuditLogs.Add(new AuditLog
            {
                Username = _currentUserService.CurrentUsername,
                ModuleName = "Security",
                ActionType = "ToggleUserActive",
                EntityName = "User",
                Description = $"User '{user.Username}' status changed to {(user.IsActive ? "ACTIVE" : "INACTIVE")}."
            });
            await _context.SaveChangesAsync();
            TempData["AlertMessage"] = $"Status akun '{user.Username}' berhasil diubah menjadi {(user.IsActive ? "AKTIF" : "NONAKTIF")}.";
            TempData["AlertSuccess"] = true;
        }

        return RedirectToPage(new { activeTab = "users" });
    }

    public async Task<IActionResult> OnPostResetPasswordAsync(Guid userId)
    {
        var user = await _context.Users.FindAsync(userId);
        if (user != null)
        {
            user.PasswordHash = CurrentUserService.HashPassword("password123");
            _context.AuditLogs.Add(new AuditLog
            {
                Username = _currentUserService.CurrentUsername,
                ModuleName = "Security",
                ActionType = "ResetPassword",
                EntityName = "User",
                Description = $"Temporary password reset issued for user '{user.Username}' (reset ke default 'password123')."
            });
            await _context.SaveChangesAsync();
            TempData["AlertMessage"] = $"Password pengguna '{user.Username}' berhasil di-reset ke default: 'password123'.";
            TempData["AlertSuccess"] = true;
        }

        return RedirectToPage(new { activeTab = "users" });
    }

    public async Task<IActionResult> OnPostAssignRoleAsync(Guid userId, Guid roleId)
    {
        var existingUserRole = await _context.UserRoles.FirstOrDefaultAsync(ur => ur.UserId == userId);
        var targetRole = await _context.Roles.FindAsync(roleId);
        var user = await _context.Users.FindAsync(userId);

        if (user != null && targetRole != null)
        {
            if (existingUserRole != null)
            {
                _context.UserRoles.Remove(existingUserRole);
            }

            _context.UserRoles.Add(new UserRole
            {
                UserId = userId,
                RoleId = roleId
            });

            _context.AuditLogs.Add(new AuditLog
            {
                Username = _currentUserService.CurrentUsername,
                ModuleName = "Security",
                ActionType = "AssignRole",
                EntityName = "UserRole",
                Description = $"Assigned role '{targetRole.Name}' to user '{user.Username}'."
            });

            await _context.SaveChangesAsync();
            TempData["AlertMessage"] = $"Role pengguna '{user.Username}' berhasil diperbarui menjadi '{targetRole.Name}'.";
            TempData["AlertSuccess"] = true;
        }

        return RedirectToPage(new { activeTab = "users" });
    }

    #endregion

    #region Role CRUD Handlers

    public async Task<IActionResult> OnPostCreateRoleAsync(string name, UserRoleType roleType, int hierarchyLevel, string description)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            TempData["AlertMessage"] = "Nama Role wajib diisi.";
            TempData["AlertSuccess"] = false;
            return RedirectToPage(new { activeTab = "roles" });
        }

        var normName = name.Trim();
        if (await _context.Roles.AnyAsync(r => r.Name.ToLower() == normName.ToLower()))
        {
            TempData["AlertMessage"] = $"Role dengan nama '{normName}' sudah terdaftar.";
            TempData["AlertSuccess"] = false;
            return RedirectToPage(new { activeTab = "roles" });
        }

        var newRole = new Role
        {
            Name = normName,
            RoleType = roleType,
            HierarchyLevel = hierarchyLevel > 0 ? hierarchyLevel : 1,
            Description = description?.Trim() ?? string.Empty
        };

        _context.Roles.Add(newRole);
        _context.AuditLogs.Add(new AuditLog
        {
            Username = _currentUserService.CurrentUsername,
            ModuleName = "Security",
            ActionType = "CreateRole",
            EntityName = "Role",
            Description = $"Membuat role wewenang baru '{newRole.Name}' (Level {newRole.HierarchyLevel})."
        });

        await _context.SaveChangesAsync();

        TempData["AlertMessage"] = $"Role '{newRole.Name}' berhasil ditambahkan ke dalam sistem.";
        TempData["AlertSuccess"] = true;
        return RedirectToPage(new { activeTab = "roles" });
    }

    public async Task<IActionResult> OnPostUpdateRoleAsync(Guid roleId, string name, int hierarchyLevel, string description)
    {
        var role = await _context.Roles.FindAsync(roleId);
        if (role == null)
        {
            TempData["AlertMessage"] = "Role tidak ditemukan.";
            TempData["AlertSuccess"] = false;
            return RedirectToPage(new { activeTab = "roles" });
        }

        role.Name = name.Trim();
        role.HierarchyLevel = hierarchyLevel > 0 ? hierarchyLevel : 1;
        role.Description = description?.Trim() ?? string.Empty;

        _context.AuditLogs.Add(new AuditLog
        {
            Username = _currentUserService.CurrentUsername,
            ModuleName = "Security",
            ActionType = "UpdateRole",
            EntityName = "Role",
            Description = $"Memperbarui data dan deskripsi kewenangan role '{role.Name}'."
        });

        await _context.SaveChangesAsync();

        TempData["AlertMessage"] = $"Role '{role.Name}' berhasil diperbarui.";
        TempData["AlertSuccess"] = true;
        return RedirectToPage(new { activeTab = "roles" });
    }

    public async Task<IActionResult> OnPostDeleteRoleAsync(Guid roleId)
    {
        var role = await _context.Roles.FindAsync(roleId);
        if (role == null)
        {
            TempData["AlertMessage"] = "Role tidak ditemukan.";
            TempData["AlertSuccess"] = false;
            return RedirectToPage(new { activeTab = "roles" });
        }

        int userCount = await _context.UserRoles.CountAsync(ur => ur.RoleId == roleId);
        if (userCount > 0)
        {
            TempData["AlertMessage"] = $"Role '{role.Name}' tidak dapat dihapus karena masih digunakan oleh {userCount} akun pengguna aktif! Pindahkan pengguna ke role lain terlebih dahulu.";
            TempData["AlertSuccess"] = false;
            return RedirectToPage(new { activeTab = "roles" });
        }

        if (role.Name == "Super Admin" || role.Name == "Admin HRD" || role.Name == "Direksi" || role.Name == "Kepala Departemen" || role.Name == "Staff Karyawan")
        {
            TempData["AlertMessage"] = $"Role '{role.Name}' adalah role dasar sistem dan dilindungi dari penghapusan.";
            TempData["AlertSuccess"] = false;
            return RedirectToPage(new { activeTab = "roles" });
        }

        _context.Roles.Remove(role);
        _context.AuditLogs.Add(new AuditLog
        {
            Username = _currentUserService.CurrentUsername,
            ModuleName = "Security",
            ActionType = "DeleteRole",
            EntityName = "Role",
            Description = $"Menghapus role '{role.Name}' dari sistem."
        });

        await _context.SaveChangesAsync();

        TempData["AlertMessage"] = $"Role '{role.Name}' berhasil dihapus.";
        TempData["AlertSuccess"] = true;
        return RedirectToPage(new { activeTab = "roles" });
    }

    #endregion

    #region Delegation & QA Handlers

    public async Task<IActionResult> OnPostCreateDelegationAsync(Guid delegatorId, Guid delegateeId, DateTime startDate, DateTime endDate, string allowedTypes, string reason)
    {
        if (delegatorId == delegateeId)
        {
            TempData["AlertMessage"] = "Pemberi delegasi tidak boleh sama dengan penerima delegasi.";
            TempData["AlertSuccess"] = false;
            return RedirectToPage(new { activeTab = "delegations" });
        }

        var delegation = new Delegation
        {
            DelegatorId = delegatorId,
            DelegateeId = delegateeId,
            StartDate = startDate,
            EndDate = endDate,
            AllowedDocumentTypes = string.IsNullOrWhiteSpace(allowedTypes) ? "ALL" : allowedTypes,
            Reason = reason,
            IsActive = true
        };

        _context.Delegations.Add(delegation);
        _context.AuditLogs.Add(new AuditLog
        {
            Username = _currentUserService.CurrentUsername,
            ModuleName = "Workflow",
            ActionType = "CreateDelegation",
            EntityName = "Delegation",
            Description = $"Created approval delegation from employee ID '{delegatorId}' to '{delegateeId}'."
        });

        await _context.SaveChangesAsync();
        TempData["AlertMessage"] = "Delegasi wewenang approval berhasil disimpan dan aktif.";
        TempData["AlertSuccess"] = true;

        return RedirectToPage(new { activeTab = "delegations" });
    }

    public async Task<IActionResult> OnPostToggleDelegationAsync(Guid delegationId)
    {
        var delegation = await _context.Delegations.FindAsync(delegationId);
        if (delegation != null)
        {
            delegation.IsActive = !delegation.IsActive;
            _context.AuditLogs.Add(new AuditLog
            {
                Username = _currentUserService.CurrentUsername,
                ModuleName = "Workflow",
                ActionType = "ToggleDelegation",
                EntityName = "Delegation",
                Description = $"Toggled delegation status to {(delegation.IsActive ? "ACTIVE" : "INACTIVE")}."
            });
            await _context.SaveChangesAsync();
            TempData["AlertMessage"] = $"Status delegasi wewenang berhasil diubah menjadi {(delegation.IsActive ? "AKTIF" : "NONAKTIF")}.";
            TempData["AlertSuccess"] = true;
        }

        return RedirectToPage(new { activeTab = "delegations" });
    }

    public async Task<IActionResult> OnPostRunQaTestsAsync()
    {
        QaTestResults = await _systemQaService.RunAllBusinessRuleTestsAsync();
        HasRunQa = true;
        ActiveTab = "qa";
        await OnGetAsync(activeTab: "qa");
        return Page();
    }

    #endregion
}
