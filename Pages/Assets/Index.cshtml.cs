using EnterpriseHRIS.Data;
using EnterpriseHRIS.Models;
using EnterpriseHRIS.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace EnterpriseHRIS.Pages.Assets;

public class IndexModel : PageModel
{
    private readonly AppDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public IndexModel(AppDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public List<Asset> AllAssets { get; set; } = new();
    public List<AssetAssignment> Assignments { get; set; } = new();
    public List<Employee> Employees { get; set; } = new();
    public List<Asset> AvailableAssets => AllAssets.Where(a => !a.IsAssigned).ToList();

    public UserRoleType Role => _currentUserService.CurrentRole;
    public bool CanManageAssets => Role == UserRoleType.AdminHrd || Role == UserRoleType.SuperAdmin || Role == UserRoleType.Direksi;

    public string? AlertMessage { get; set; }
    public bool AlertSuccess { get; set; }

    public async Task OnGetAsync()
    {
        AllAssets = await _context.Assets.OrderBy(a => a.AssetCode).ToListAsync();

        Assignments = await _context.AssetAssignments
            .Include(a => a.Asset)
            .Include(a => a.Employee)
                .ThenInclude(e => e.Department)
            .OrderByDescending(a => a.AssignedDate)
            .ToListAsync();

        Employees = await _context.Employees.OrderBy(e => e.FullName).ToListAsync();
    }

    public async Task<IActionResult> OnPostCreateAssetAsync(string assetCode, string name, string category, string serialNumber, string condition)
    {
        if (!CanManageAssets)
        {
            AlertMessage = "Anda tidak memiliki kewenangan menambah aset inventaris.";
            AlertSuccess = false;
            await OnGetAsync();
            return Page();
        }

        if (await _context.Assets.AnyAsync(a => a.AssetCode == assetCode))
        {
            AlertMessage = $"Kode aset '{assetCode}' sudah terdaftar dalam sistem.";
            AlertSuccess = false;
            await OnGetAsync();
            return Page();
        }

        var asset = new Asset
        {
            AssetCode = assetCode,
            Name = name,
            Category = category,
            SerialNumber = serialNumber,
            Condition = condition,
            IsAssigned = false
        };

        _context.Assets.Add(asset);
        await _context.SaveChangesAsync();

        AlertMessage = $"Aset baru '{name}' ({assetCode}) berhasil ditambahkan ke inventaris perusahaan.";
        AlertSuccess = true;

        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostAssignAssetAsync(Guid assetId, Guid employeeId, string notes)
    {
        if (!CanManageAssets)
        {
            AlertMessage = "Anda tidak memiliki kewenangan menyerahkan aset ke karyawan.";
            AlertSuccess = false;
            await OnGetAsync();
            return Page();
        }

        var asset = await _context.Assets.FindAsync(assetId);
        var emp = await _context.Employees.FindAsync(employeeId);

        if (asset != null && emp != null && !asset.IsAssigned)
        {
            asset.IsAssigned = true;

            var assignment = new AssetAssignment
            {
                AssetId = asset.Id,
                EmployeeId = emp.Id,
                AssignedDate = DateTime.Today,
                Notes = string.IsNullOrWhiteSpace(notes) ? "Serah terima perangkat kerja resmi" : notes
            };

            _context.AssetAssignments.Add(assignment);
            await _context.SaveChangesAsync();

            AlertMessage = $"Perangkat '{asset.Name}' ({asset.AssetCode}) berhasil diserahkan kepada {emp.FullName}.";
            AlertSuccess = true;
        }

        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostReturnAssetAsync(Guid assignmentId, string returnCondition, string notes)
    {
        if (!CanManageAssets)
        {
            AlertMessage = "Anda tidak memiliki kewenangan memproses pengembalian aset.";
            AlertSuccess = false;
            await OnGetAsync();
            return Page();
        }

        var assignment = await _context.AssetAssignments
            .Include(a => a.Asset)
            .Include(a => a.Employee)
            .FirstOrDefaultAsync(a => a.Id == assignmentId);

        if (assignment != null && assignment.ReturnedDate == null)
        {
            assignment.ReturnedDate = DateTime.Today;
            assignment.Notes = $"Dikembalikan ({DateTime.Today:dd/MM/yyyy}): {notes} [Kondisi: {returnCondition}]";

            if (assignment.Asset != null)
            {
                assignment.Asset.IsAssigned = false;
                assignment.Asset.Condition = returnCondition;
            }

            await _context.SaveChangesAsync();

            AlertMessage = $"Aset '{assignment.Asset?.Name}' berhasil dikembalikan oleh {assignment.Employee.FullName} (Clearance Selesai).";
            AlertSuccess = true;
        }

        return RedirectToPage();
    }
}
