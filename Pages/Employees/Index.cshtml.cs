using EnterpriseHRIS.Data;
using EnterpriseHRIS.Models;
using EnterpriseHRIS.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace EnterpriseHRIS.Pages.Employees;

public class IndexModel : PageModel
{
    private readonly AppDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public IndexModel(AppDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public List<Employee> Employees { get; set; } = new();
    public List<Employee> ExpiringContracts { get; set; } = new();
    public List<Department> Departments { get; set; } = new();
    public List<Position> Positions { get; set; } = new();
    public UserRoleType Role => _currentUserService.CurrentRole;
    public bool CanManageEmployees => Role == UserRoleType.AdminHrd || Role == UserRoleType.SuperAdmin || Role == UserRoleType.Direksi;

    public string? AlertMessage { get; set; }
    public bool AlertSuccess { get; set; }

    public async Task OnGetAsync()
    {
        Employees = await _context.Employees
            .Include(e => e.Department)
            .Include(e => e.Position)
            .Include(e => e.Manager)
            .OrderBy(e => e.Department.Name)
            .ThenBy(e => e.FullName)
            .ToListAsync();

        ExpiringContracts = await _context.Employees
            .Include(e => e.Department)
            .Include(e => e.Position)
            .Where(e => e.EmploymentStatus == EmploymentStatus.Contract && e.ContractEndDate != null && e.ContractEndDate <= DateTime.Today.AddDays(90))
            .OrderBy(e => e.ContractEndDate)
            .ToListAsync();

        Departments = await _context.Departments.OrderBy(d => d.Name).ToListAsync();
        Positions = await _context.Positions.OrderBy(p => p.Title).ToListAsync();
    }

    public async Task<IActionResult> OnPostCreateEmployeeAsync(
        string nik, string fullName, string gender, DateTime birthDate, string birthPlace,
        string idCardNumber, string npwp, string bpjsTk, string bpjsKes, string phone,
        string email, string domicileAddress, string maritalStatus, string taxStatusPtkp,
        string bankName, string bankAccountNumber, string bankAccountHolder,
        Guid departmentId, Guid positionId, Guid? managerId,
        EmploymentStatus employmentStatus, DateTime joinDate, DateTime? contractEndDate,
        decimal basicSalary, decimal positionAllowance, decimal transportAllowance, decimal mealAllowance)
    {
        if (!CanManageEmployees)
        {
            AlertMessage = "Anda tidak memiliki kewenangan menambah pegawai baru.";
            AlertSuccess = false;
            await OnGetAsync();
            return Page();
        }

        if (await _context.Employees.AnyAsync(e => e.Nik == nik || e.Email == email))
        {
            AlertMessage = "NIK atau Email pegawai sudah terdaftar dalam sistem.";
            AlertSuccess = false;
            await OnGetAsync();
            return Page();
        }

        var newEmp = new Employee
        {
            Nik = nik,
            FullName = fullName,
            Gender = gender,
            BirthDate = birthDate,
            BirthPlace = birthPlace,
            IdCardNumber = idCardNumber,
            Npwp = npwp,
            BpjsTkNumber = bpjsTk,
            BpjsKesNumber = bpjsKes,
            Phone = phone,
            Email = email,
            DomicileAddress = domicileAddress,
            MaritalStatus = maritalStatus,
            TaxStatusPtkp = taxStatusPtkp,
            BankName = bankName,
            BankAccountNumber = bankAccountNumber,
            BankAccountHolder = bankAccountHolder,
            DepartmentId = departmentId,
            PositionId = positionId,
            ManagerId = managerId,
            EmploymentStatus = employmentStatus,
            JoinDate = joinDate,
            ContractEndDate = contractEndDate,
            BasicSalary = basicSalary,
            PositionAllowance = positionAllowance,
            TransportAllowance = transportAllowance,
            MealAllowance = mealAllowance,
            IsActive = true
        };

        _context.Employees.Add(newEmp);

        // Also create user account
        var username = email.Split('@')[0].ToLower();
        var staffRole = await _context.Roles.FirstOrDefaultAsync(r => r.RoleType == UserRoleType.Staff);
        var newUser = new User
        {
            Username = username,
            Email = email,
            PasswordHash = "hashed_default_enterprise",
            EmployeeId = newEmp.Id,
            IsActive = true
        };
        _context.Users.Add(newUser);
        await _context.SaveChangesAsync();

        if (staffRole != null)
        {
            _context.UserRoles.Add(new UserRole { UserId = newUser.Id, RoleId = staffRole.Id });
        }

        // Allocate default leave balance
        var annualLeave = await _context.LeaveTypes.FirstOrDefaultAsync(l => l.Code == "CT-01");
        if (annualLeave != null)
        {
            _context.LeaveBalances.Add(new LeaveBalance
            {
                EmployeeId = newEmp.Id,
                LeaveTypeId = annualLeave.Id,
                PeriodYear = DateTime.Today.Year,
                AllocatedQuota = 12,
                UsedQuota = 0,
                ReservedQuota = 0
            });
        }

        // Allocate medical policy
        var policy = await _context.MedicalPolicies.FirstOrDefaultAsync();
        if (policy != null)
        {
            _context.MedicalEntitlements.Add(new MedicalEntitlement
            {
                EmployeeId = newEmp.Id,
                MedicalPolicyId = policy.Id,
                PeriodYear = DateTime.Today.Year,
                AnnualLimit = policy.AnnualLimitEmployee,
                UsedAmount = 0,
                ReservedAmount = 0
            });
        }

        await _context.SaveChangesAsync();

        AlertMessage = $"Karyawan baru '{fullName}' (NIK: {nik}) berhasil didaftarkan lengkap dengan akun portal ESS, saldo cuti, dan plafon medis!";
        AlertSuccess = true;

        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostMutateEmployeeAsync(
        Guid employeeId, Guid departmentId, Guid positionId, decimal newBasicSalary, string movementType, string skNumber, string reason)
    {
        if (!CanManageEmployees)
        {
            AlertMessage = "Anda tidak memiliki kewenangan melakukan mutasi atau promosi pegawai.";
            AlertSuccess = false;
            await OnGetAsync();
            return Page();
        }

        var emp = await _context.Employees
            .Include(e => e.Department)
            .Include(e => e.Position)
            .FirstOrDefaultAsync(e => e.Id == employeeId);

        if (emp == null)
        {
            AlertMessage = "Pegawai tidak ditemukan.";
            AlertSuccess = false;
            await OnGetAsync();
            return Page();
        }

        var oldDept = emp.Department?.Name ?? "-";
        var oldPos = emp.Position?.Title ?? "-";
        var oldSalary = emp.BasicSalary;

        var targetDept = await _context.Departments.FindAsync(departmentId);
        var targetPos = await _context.Positions.FindAsync(positionId);

        emp.DepartmentId = departmentId;
        emp.PositionId = positionId;
        if (newBasicSalary > 0)
        {
            emp.BasicSalary = newBasicSalary;
        }

        _context.AuditLogs.Add(new AuditLog
        {
            Username = _currentUserService.CurrentUsername,
            ModuleName = "CareerMovement",
            ActionType = movementType ?? "CareerMovement",
            EntityName = "Employee",
            Description = $"[{movementType?.ToUpper() ?? "MUTASI"}] SK: {skNumber} — {emp.FullName} (NIK: {emp.Nik}) dipindahkan dari {oldPos} ({oldDept}) gaji Rp {oldSalary:N0} ke {targetPos?.Title} ({targetDept?.Name}) gaji Rp {emp.BasicSalary:N0}. Alasan: {reason}"
        });

        await _context.SaveChangesAsync();

        AlertMessage = $"Perubahan Karir / {movementType} untuk '{emp.FullName}' berhasil disahkan dengan No. SK: {skNumber}!";
        AlertSuccess = true;

        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostExtendContractAsync(Guid employeeId, DateTime newContractEndDate, string extensionNotes)
    {
        if (!CanManageEmployees)
        {
            AlertMessage = "Anda tidak memiliki kewenangan memperpanjang kontrak pegawai.";
            AlertSuccess = false;
            await OnGetAsync();
            return Page();
        }

        var emp = await _context.Employees.FindAsync(employeeId);
        if (emp != null)
        {
            var oldEnd = emp.ContractEndDate?.ToString("dd MMM yyyy") ?? "-";
            emp.ContractEndDate = newContractEndDate;

            _context.AuditLogs.Add(new AuditLog
            {
                Username = _currentUserService.CurrentUsername,
                ModuleName = "ContractManagement",
                ActionType = "ExtendContract",
                EntityName = "Employee",
                Description = $"Perpanjangan kontrak {emp.FullName} (NIK: {emp.Nik}) dari {oldEnd} menjadi {newContractEndDate:dd MMM yyyy}. Catatan: {extensionNotes}"
            });

            await _context.SaveChangesAsync();
            AlertMessage = $"Kontrak kerja '{emp.FullName}' berhasil diperpanjang hingga {newContractEndDate:dd MMMM yyyy}!";
            AlertSuccess = true;
        }

        return RedirectToPage();
    }
}
