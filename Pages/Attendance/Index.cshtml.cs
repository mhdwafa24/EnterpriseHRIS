using EnterpriseHRIS.Data;
using EnterpriseHRIS.Models;
using EnterpriseHRIS.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace EnterpriseHRIS.Pages.Attendance;

public class IndexModel : PageModel
{
    private readonly AppDbContext _context;
    private readonly ICurrentUserService _currentUserService;
    private readonly IApprovalService _approvalService;

    public IndexModel(AppDbContext context, ICurrentUserService currentUserService, IApprovalService approvalService)
    {
        _context = context;
        _currentUserService = currentUserService;
        _approvalService = approvalService;
    }

    public List<AttendanceRecord> Records { get; set; } = new();
    public List<AttendanceCorrection> Corrections { get; set; } = new();
    public List<WorkLocation> AllLocations { get; set; } = new();
    public WorkLocation? Location { get; set; }
    public Shift? Shift { get; set; }
    public AttendanceRecord? TodayRecord { get; set; }
    public UserRoleType Role => _currentUserService.CurrentRole;
    public bool CanManageLocations => Role == UserRoleType.AdminHrd || Role == UserRoleType.SuperAdmin || Role == UserRoleType.Direksi;

    public string? AlertMessage { get; set; }
    public bool AlertSuccess { get; set; }

    public async Task OnGetAsync()
    {
        AllLocations = await _context.WorkLocations.OrderBy(w => w.Name).ToListAsync();
        Location = AllLocations.FirstOrDefault(w => w.IsActive) ?? await _context.WorkLocations.FirstOrDefaultAsync();
        Shift = await _context.Shifts.FirstOrDefaultAsync();

        var emp = _currentUserService.CurrentEmployee;
        if (emp != null)
        {
            var today = DateTime.Today;
            TodayRecord = await _context.AttendanceRecords
                .FirstOrDefaultAsync(a => a.EmployeeId == emp.Id && a.WorkDate == today);

            if (Role == UserRoleType.AdminHrd || Role == UserRoleType.Direksi || Role == UserRoleType.SuperAdmin)
            {
                Records = await _context.AttendanceRecords
                    .Include(a => a.Employee)
                        .ThenInclude(e => e.Department)
                    .OrderByDescending(a => a.WorkDate)
                    .ThenByDescending(a => a.ClockInTime)
                    .Take(50)
                    .ToListAsync();

                Corrections = await _context.AttendanceCorrections
                    .Include(c => c.Employee)
                    .OrderByDescending(c => c.CreatedAt)
                    .ToListAsync();
            }
            else if (Role == UserRoleType.KepalaDepartemen)
            {
                Records = await _context.AttendanceRecords
                    .Include(a => a.Employee)
                    .Where(a => a.Employee.DepartmentId == emp.DepartmentId)
                    .OrderByDescending(a => a.WorkDate)
                    .Take(50)
                    .ToListAsync();

                Corrections = await _context.AttendanceCorrections
                    .Include(c => c.Employee)
                    .Where(c => c.Employee.DepartmentId == emp.DepartmentId)
                    .OrderByDescending(c => c.CreatedAt)
                    .ToListAsync();
            }
            else
            {
                Records = await _context.AttendanceRecords
                    .Where(a => a.EmployeeId == emp.Id)
                    .OrderByDescending(a => a.WorkDate)
                    .Take(30)
                    .ToListAsync();

                Corrections = await _context.AttendanceCorrections
                    .Include(c => c.Employee)
                    .Where(c => c.EmployeeId == emp.Id)
                    .OrderByDescending(c => c.CreatedAt)
                    .ToListAsync();
            }
        }
    }

    public async Task<IActionResult> OnPostSubmitCorrectionAsync(DateTime targetDate, string clockIn, string clockOut, string reason)
    {
        var emp = _currentUserService.CurrentEmployee;
        if (emp == null) return RedirectToPage();

        if (!TimeSpan.TryParse(clockIn, out var parsedIn) || !TimeSpan.TryParse(clockOut, out var parsedOut))
        {
            AlertMessage = "Format jam masuk atau jam pulang tidak valid.";
            AlertSuccess = false;
            await OnGetAsync();
            return Page();
        }

        var corr = new AttendanceCorrection
        {
            RequestNumber = $"CORR-{DateTime.Today:yyyyMM}-{Random.Shared.Next(100, 999)}",
            EmployeeId = emp.Id,
            TargetDate = targetDate,
            CorrectedClockIn = parsedIn,
            CorrectedClockOut = parsedOut,
            Reason = reason,
            Status = ApprovalStatus.PendingDeptHead,
            CreatedAt = DateTime.UtcNow
        };

        _context.AttendanceCorrections.Add(corr);
        await _context.SaveChangesAsync();

        await _approvalService.CreateApprovalAsync("AttendanceCorrection", corr.Id, corr.RequestNumber, emp.Id);

        AlertMessage = $"Pengajuan koreksi presensi {corr.RequestNumber} berhasil dikirimkan ke atasan untuk disetujui.";
        AlertSuccess = true;

        await OnGetAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostUpdateLocationAsync(Guid locationId, string name, double latitude, double longitude, int radiusMeters, bool isActive)
    {
        if (!CanManageLocations)
        {
            AlertMessage = "Anda tidak memiliki kewenangan mengubah pengaturan lokasi kantor.";
            AlertSuccess = false;
            await OnGetAsync();
            return Page();
        }

        var loc = await _context.WorkLocations.FindAsync(locationId);
        if (loc != null)
        {
            var oldName = loc.Name;
            var oldLat = loc.Latitude;
            var oldLng = loc.Longitude;
            var oldRadius = loc.RadiusMeters;

            loc.Name = name;
            loc.Latitude = latitude;
            loc.Longitude = longitude;
            loc.RadiusMeters = radiusMeters;
            loc.IsActive = isActive;

            _context.AuditLogs.Add(new AuditLog
            {
                Username = _currentUserService.CurrentUsername,
                ModuleName = "AttendanceSettings",
                ActionType = "UpdateWorkLocation",
                EntityName = "WorkLocation",
                Description = $"Pembaruan lokasi '{name}': Lat {latitude}, Lng {longitude}, Radius {radiusMeters}m (Sebelumnya: {oldName} Lat {oldLat}, Lng {oldLng}, Radius {oldRadius}m)"
            });

            await _context.SaveChangesAsync();
            AlertMessage = $"Titik lokasi kantor '{name}' dan radius ({radiusMeters}m) berhasil disimpan dan diperbarui!";
            AlertSuccess = true;
        }

        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostCreateLocationAsync(string name, double latitude, double longitude, int radiusMeters)
    {
        if (!CanManageLocations)
        {
            AlertMessage = "Anda tidak memiliki kewenangan menambah kantor baru.";
            AlertSuccess = false;
            await OnGetAsync();
            return Page();
        }

        var newLoc = new WorkLocation
        {
            Name = name,
            Latitude = latitude,
            Longitude = longitude,
            RadiusMeters = radiusMeters,
            IsActive = true
        };

        _context.WorkLocations.Add(newLoc);
        _context.AuditLogs.Add(new AuditLog
        {
            Username = _currentUserService.CurrentUsername,
            ModuleName = "AttendanceSettings",
            ActionType = "CreateWorkLocation",
            EntityName = "WorkLocation",
            Description = $"Menambahkan lokasi kantor baru '{name}' (Lat: {latitude}, Lng: {longitude}, Radius: {radiusMeters}m)"
        });

        await _context.SaveChangesAsync();
        AlertMessage = $"Lokasi kantor baru '{name}' berhasil didaftarkan dengan radius {radiusMeters} meter!";
        AlertSuccess = true;

        return RedirectToPage();
    }
}
