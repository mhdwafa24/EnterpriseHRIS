using EnterpriseHRIS.Data;
using EnterpriseHRIS.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace EnterpriseHRIS.Pages.Employees;

public class OrgChartModel : PageModel
{
    private readonly AppDbContext _context;

    public OrgChartModel(AppDbContext context)
    {
        _context = context;
    }

    public List<Employee> AllEmployees { get; set; } = new();
    public Employee? Ceo { get; set; }
    public List<Employee> DirectReportsCeo { get; set; } = new();
    public List<Department> Departments { get; set; } = new();

    public async Task OnGetAsync()
    {
        AllEmployees = await _context.Employees
            .Include(e => e.Department)
            .Include(e => e.Position)
            .OrderBy(e => e.FullName)
            .ToListAsync();

        Departments = await _context.Departments
            .Include(d => d.HeadEmployee)
            .Include(d => d.Employees)
                .ThenInclude(e => e.Position)
            .ToListAsync();

        Ceo = AllEmployees.FirstOrDefault(e => e.Position.Code == "CEO");
        if (Ceo != null)
        {
            DirectReportsCeo = AllEmployees
                .Where(e => e.ManagerId == Ceo.Id)
                .ToList();
        }
    }
}
