using EnterpriseHRIS.Data;
using EnterpriseHRIS.Models;
using EnterpriseHRIS.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace EnterpriseHRIS.Pages.Training;

public class IndexModel : PageModel
{
    private readonly AppDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public IndexModel(AppDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public List<TrainingSession> TrainingSessions { get; set; } = new();
    public Employee? CurrentEmp => _currentUserService.CurrentEmployee;
    public UserRoleType CurrentRole => _currentUserService.CurrentRole;
    public bool CanManageTraining => CurrentRole == UserRoleType.AdminHrd || CurrentRole == UserRoleType.SuperAdmin || CurrentRole == UserRoleType.Direksi;

    public string? AlertMessage { get; set; }
    public bool AlertSuccess { get; set; }

    public async Task OnGetAsync()
    {
        TrainingSessions = await _context.TrainingSessions
            .Include(t => t.Organizer)
            .Include(t => t.Participants)
                .ThenInclude(p => p.Employee)
            .OrderByDescending(t => t.StartDate)
            .ToListAsync();
    }

    public async Task<IActionResult> OnPostEnrollAsync(Guid sessionId)
    {
        if (CurrentEmp == null)
        {
            AlertMessage = "Silakan login sebagai karyawan untuk mendaftar pelatihan.";
            AlertSuccess = false;
            await OnGetAsync();
            return Page();
        }

        var session = await _context.TrainingSessions
            .Include(t => t.Participants)
            .FirstOrDefaultAsync(t => t.Id == sessionId);

        if (session == null) return RedirectToPage();

        if (session.Participants.Any(p => p.EmployeeId == CurrentEmp.Id))
        {
            AlertMessage = "Anda sudah terdaftar dalam sesi pelatihan ini.";
            AlertSuccess = false;
            await OnGetAsync();
            return Page();
        }

        if (session.Participants.Count >= session.MaxParticipants)
        {
            AlertMessage = "Kuota peserta untuk sesi pelatihan ini telah penuh.";
            AlertSuccess = false;
            await OnGetAsync();
            return Page();
        }

        session.Participants.Add(new TrainingParticipant
        {
            EmployeeId = CurrentEmp.Id,
            Status = "Registered",
            RegisteredAt = DateTime.UtcNow
        });

        await _context.SaveChangesAsync();
        AlertMessage = $"Pendaftaran berhasil! Anda telah terdaftar pada sesi '{session.Title}'.";
        AlertSuccess = true;

        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostCreateSessionAsync(string title, string category, string trainer, string location, DateTime startDate, DateTime endDate, int durationHours, int maxParticipants, string description)
    {
        if (CurrentEmp == null || !CanManageTraining)
        {
            AlertMessage = "Anda tidak memiliki kewenangan membuka program pelatihan.";
            AlertSuccess = false;
            await OnGetAsync();
            return Page();
        }

        var session = new TrainingSession
        {
            Title = title,
            Category = category,
            Trainer = trainer,
            Location = location,
            StartDate = startDate,
            EndDate = endDate,
            DurationHours = durationHours,
            MaxParticipants = maxParticipants,
            Description = description,
            OrganizerId = CurrentEmp.Id,
            Status = "Planned"
        };

        _context.TrainingSessions.Add(session);
        await _context.SaveChangesAsync();

        AlertMessage = "Sesi pelatihan baru berhasil dijadwalkan dan dibuka untuk pendaftaran.";
        AlertSuccess = true;

        return RedirectToPage();
    }
}
