using EnterpriseHRIS.Data;
using EnterpriseHRIS.Models;
using EnterpriseHRIS.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EnterpriseHRIS.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AttendanceApiController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public AttendanceApiController(AppDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    [HttpPost("clock-in")]
    public async Task<IActionResult> ClockIn([FromBody] ClockInRequest req)
    {
        var emp = _currentUserService.CurrentEmployee;
        if (emp == null)
            return BadRequest(new { success = false, message = "Employee context not found." });

        var today = DateTime.Today;
        var existing = await _context.AttendanceRecords
            .FirstOrDefaultAsync(a => a.EmployeeId == emp.Id && a.WorkDate == today);

        if (existing != null && existing.ClockInTime.HasValue)
        {
            return BadRequest(new { success = false, message = "Anda sudah melakukan Clock In hari ini!" });
        }

        var shift = await _context.Shifts.FirstAsync();
        var now = DateTime.Now;

        // Calculate late minutes
        var scheduledStart = today.Add(shift.StartTime).AddMinutes(shift.GracePeriodMinutes);
        int lateMins = 0;
        if (now > scheduledStart)
        {
            lateMins = (int)(now - scheduledStart).TotalMinutes;
        }

        // Dynamic Geofence check against all active work locations
        var activeLocations = await _context.WorkLocations.Where(w => w.IsActive).ToListAsync();
        bool isWfh = req.IsWfh;
        string officeName = "HQ Sudirman";
        double closestDist = 0;

        if (!isWfh && activeLocations.Any() && req.Latitude.HasValue && req.Longitude.HasValue)
        {
            var closest = activeLocations
                .Select(loc => new { Location = loc, Distance = CalculateDistanceMeters(loc.Latitude, loc.Longitude, req.Latitude.Value, req.Longitude.Value) })
                .OrderBy(x => x.Distance)
                .First();

            officeName = closest.Location.Name;
            closestDist = closest.Distance;

            if (closest.Distance > closest.Location.RadiusMeters)
            {
                return BadRequest(new { success = false, message = $"Lokasi di luar radius kantor ({closest.Distance:F0}m dari batas {closest.Location.RadiusMeters}m di {closest.Location.Name}). Harap aktifkan WFH jika bekerja di luar area kantor." });
            }
        }

        // Save biometric selfie photo if provided
        string photoUrl = "/images/avatars/attendance_selfie.png";
        if (!string.IsNullOrEmpty(req.PhotoBase64) && req.PhotoBase64.Contains(","))
        {
            try
            {
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "attendance");
                Directory.CreateDirectory(uploadsFolder);
                var fileName = $"clockin_{emp.Nik}_{now:yyyyMMdd_HHmmss}.jpg";
                var filePath = Path.Combine(uploadsFolder, fileName);
                
                var base64Data = req.PhotoBase64.Substring(req.PhotoBase64.IndexOf(",") + 1);
                var imageBytes = Convert.FromBase64String(base64Data);
                await System.IO.File.WriteAllBytesAsync(filePath, imageBytes);
                photoUrl = $"/uploads/attendance/{fileName}";
            }
            catch
            {
                photoUrl = "/images/avatars/attendance_selfie.png";
            }
        }

        var record = existing ?? new AttendanceRecord
        {
            EmployeeId = emp.Id,
            ShiftId = shift.Id,
            WorkDate = today
        };

        record.ClockInTime = now;
        record.ClockInLatitude = req.Latitude;
        record.ClockInLongitude = req.Longitude;
        record.ClockInPhotoUrl = photoUrl;
        record.LateMinutes = lateMins;
        record.IsWfh = isWfh;
        record.IsFaceVerified = req.IsFaceVerified;
        record.FaceConfidence = req.FaceConfidence ?? (req.IsFaceVerified ? 98.4 : null);
        record.Status = lateMins > 0 ? AttendanceStatus.Late : AttendanceStatus.Present;

        if (existing == null) _context.AttendanceRecords.Add(record);
        await _context.SaveChangesAsync();

        return Ok(new
        {
            success = true,
            message = $"Clock In berhasil dicatat pada {now:HH:mm:ss} WIB" + 
                      (lateMins > 0 ? $" (Terlambat {lateMins} menit)" : " (Tepat Waktu)") +
                      (req.IsFaceVerified ? $" • Biometrik Wajah Terverifikasi ({(record.FaceConfidence ?? 98):F1}%)" : ""),
            clockInTime = now.ToString("HH:mm:ss"),
            status = record.Status.ToString(),
            isFaceVerified = record.IsFaceVerified,
            faceConfidence = record.FaceConfidence,
            distanceMeters = closestDist,
            office = officeName
        });
    }

    [HttpPost("clock-out")]
    public async Task<IActionResult> ClockOut([FromBody] ClockOutRequest req)
    {
        var emp = _currentUserService.CurrentEmployee;
        if (emp == null)
            return BadRequest(new { success = false, message = "Employee context not found." });

        var today = DateTime.Today;
        var existing = await _context.AttendanceRecords
            .FirstOrDefaultAsync(a => a.EmployeeId == emp.Id && a.WorkDate == today);

        if (existing == null || !existing.ClockInTime.HasValue)
        {
            return BadRequest(new { success = false, message = "Anda belum melakukan Clock In hari ini!" });
        }

        if (existing.ClockOutTime.HasValue)
        {
            return BadRequest(new { success = false, message = "Anda sudah melakukan Clock Out hari ini!" });
        }

        var now = DateTime.Now;
        existing.ClockOutTime = now;
        existing.ClockOutLatitude = req.Latitude;
        existing.ClockOutLongitude = req.Longitude;

        // Save clock-out selfie if provided
        if (!string.IsNullOrEmpty(req.PhotoBase64) && req.PhotoBase64.Contains(","))
        {
            try
            {
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "attendance");
                Directory.CreateDirectory(uploadsFolder);
                var fileName = $"clockout_{emp.Nik}_{now:yyyyMMdd_HHmmss}.jpg";
                var filePath = Path.Combine(uploadsFolder, fileName);
                
                var base64Data = req.PhotoBase64.Substring(req.PhotoBase64.IndexOf(",") + 1);
                var imageBytes = Convert.FromBase64String(base64Data);
                await System.IO.File.WriteAllBytesAsync(filePath, imageBytes);
                existing.ClockOutPhotoUrl = $"/uploads/attendance/{fileName}";
            }
            catch { }
        }

        var duration = now - existing.ClockInTime.Value;
        existing.WorkHours = Math.Round(duration.TotalHours, 1);

        await _context.SaveChangesAsync();

        return Ok(new
        {
            success = true,
            message = $"Clock Out berhasil pada {now:HH:mm:ss} WIB. Total jam kerja: {existing.WorkHours} jam.",
            clockOutTime = now.ToString("HH:mm:ss"),
            workHours = existing.WorkHours
        });
    }

    [HttpGet("check-geofence")]
    public async Task<IActionResult> CheckGeofence([FromQuery] double latitude, [FromQuery] double longitude)
    {
        var activeLocations = await _context.WorkLocations.Where(w => w.IsActive).ToListAsync();
        if (!activeLocations.Any())
        {
            return Ok(new { inRadius = true, distance = 0, officeName = "Default Office", radius = 200 });
        }

        var closest = activeLocations
            .Select(loc => new 
            { 
                Location = loc, 
                Distance = CalculateDistanceMeters(loc.Latitude, loc.Longitude, latitude, longitude) 
            })
            .OrderBy(x => x.Distance)
            .First();

        return Ok(new
        {
            inRadius = closest.Distance <= closest.Location.RadiusMeters,
            distanceMeters = Math.Round(closest.Distance, 1),
            officeName = closest.Location.Name,
            radiusMeters = closest.Location.RadiusMeters,
            officeLatitude = closest.Location.Latitude,
            officeLongitude = closest.Location.Longitude
        });
    }

    private static double CalculateDistanceMeters(double lat1, double lon1, double lat2, double lon2)
    {
        var R = 6371e3; // metres
        var phi1 = lat1 * Math.PI / 180;
        var phi2 = lat2 * Math.PI / 180;
        var deltaPhi = (lat2 - lat1) * Math.PI / 180;
        var deltaLambda = (lon2 - lon1) * Math.PI / 180;

        var a = Math.Sin(deltaPhi / 2) * Math.Sin(deltaPhi / 2) +
                Math.Cos(phi1) * Math.Cos(phi2) *
                Math.Sin(deltaLambda / 2) * Math.Sin(deltaLambda / 2);
        var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));

        return R * c;
    }
}

public class ClockInRequest
{
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    public string? PhotoBase64 { get; set; }
    public bool IsWfh { get; set; }
    public bool IsFaceVerified { get; set; } = false;
    public double? FaceConfidence { get; set; }
}

public class ClockOutRequest
{
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    public string? PhotoBase64 { get; set; }
}
