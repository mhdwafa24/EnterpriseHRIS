using EnterpriseHRIS.Data;
using EnterpriseHRIS.Models;
using EnterpriseHRIS.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace EnterpriseHRIS.Pages.Documents;

public class IndexModel : PageModel
{
    private readonly AppDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public IndexModel(AppDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public List<EmployeeDocument> Documents { get; set; } = new();
    public List<Employee> Employees { get; set; } = new();
    public Employee? CurrentEmp => _currentUserService.CurrentEmployee;
    public UserRoleType CurrentRole => _currentUserService.CurrentRole;
    public bool CanUploadAll => CurrentRole == UserRoleType.AdminHrd || CurrentRole == UserRoleType.SuperAdmin || CurrentRole == UserRoleType.Direksi;

    public string? SelectedCategory { get; set; }
    public string? AlertMessage { get; set; }
    public bool AlertSuccess { get; set; }

    public async Task OnGetAsync(string? category = null)
    {
        SelectedCategory = category;
        Employees = await _context.Employees.OrderBy(e => e.FullName).ToListAsync();

        var query = _context.EmployeeDocuments
            .Include(d => d.Employee)
            .Include(d => d.UploadedBy)
            .AsQueryable();

        // RBAC filtering
        if (CurrentRole == UserRoleType.Staff && CurrentEmp != null)
        {
            query = query.Where(d => d.EmployeeId == CurrentEmp.Id);
        }

        if (!string.IsNullOrEmpty(category))
        {
            query = query.Where(d => d.Category == category);
        }

        Documents = await query.OrderByDescending(d => d.UploadedAt).ToListAsync();
    }

    public async Task<IActionResult> OnPostUploadAsync(Guid employeeId, string documentName, string category, string fileType, string visibility, string notes)
    {
        if (CurrentEmp == null) return RedirectToPage();

        var doc = new EmployeeDocument
        {
            EmployeeId = employeeId,
            DocumentName = documentName.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase) ? documentName : documentName + ".pdf",
            Category = category,
            FileType = fileType,
            FileUrl = $"/docs/{Guid.NewGuid().ToString().Substring(0, 8)}_{documentName}.pdf",
            FileSizeBytes = 1024 * 1024 + 250000, // Simulated ~1.2MB
            Visibility = visibility,
            UploadedById = CurrentEmp.Id,
            Notes = notes,
            UploadedAt = DateTime.UtcNow
        };

        _context.EmployeeDocuments.Add(doc);
        await _context.SaveChangesAsync();

        AlertMessage = $"Dokumen '{doc.DocumentName}' berhasil diunggah ke arsip kepegawaian.";
        AlertSuccess = true;

        return RedirectToPage();
    }
}
