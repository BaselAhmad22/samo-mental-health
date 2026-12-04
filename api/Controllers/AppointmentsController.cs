using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Samo.Api.Data;
using Samo.Api.Models;

namespace Samo.Api.Controllers;

[ApiController]
[Route("api/appointments")]
public class AppointmentsController(AppDbContext db) : ControllerBase
{
    private static readonly string[] DefaultSlots =
    [
        "09:00", "10:00", "11:00", "12:00",
        "14:00", "15:00", "16:00", "17:00", "18:00"
    ];

    [HttpGet("slots")]
    public async Task<IActionResult> GetSlots(
        [FromQuery] string date,
        [FromQuery(Name = "therapist_id")] int? therapistId)
    {
        if (!DateOnly.TryParse(date, CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsedDate))
            return BadRequest(new { message = "Invalid date. Use yyyy-MM-dd." });

        if (parsedDate < DateOnly.FromDateTime(DateTime.Today))
            return Ok(new { date = parsedDate.ToString("yyyy-MM-dd"), slots = Array.Empty<string>() });

        var taken = await db.Appointments
            .AsNoTracking()
            .Where(a => a.AppointmentDate == parsedDate
                        && a.Status != "cancelled"
                        && (therapistId == null || a.TherapistId == therapistId))
            .Select(a => a.StartTime)
            .ToListAsync();

        var takenKeys = taken
            .Select(t => $"{t.Hours:D2}:{t.Minutes:D2}")
            .ToHashSet(StringComparer.Ordinal);

        var slots = DefaultSlots.Where(s => !takenKeys.Contains(s)).ToList();
        return Ok(new { date = parsedDate.ToString("yyyy-MM-dd"), slots });
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateAppointmentRequest req)
    {
        var errors = new Dictionary<string, string>();

        if (string.IsNullOrWhiteSpace(req.FullName) || req.FullName.Trim().Length < 2)
            errors["full_name"] = "Name is required.";
        if (string.IsNullOrWhiteSpace(req.Phone) || req.Phone.Trim().Length < 7)
            errors["phone"] = "Phone is required.";
        if (req.ServiceId <= 0)
            errors["service_id"] = "Service is required.";
        if (!DateOnly.TryParse(req.AppointmentDate, CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
            errors["appointment_date"] = "Invalid date.";
        if (!TimeSpan.TryParse(req.StartTime, CultureInfo.InvariantCulture, out var start))
            errors["start_time"] = "Invalid time.";

        if (errors.Count > 0)
            return BadRequest(new { message = "Please fix the highlighted fields.", errors });

        var service = await db.Services.FirstOrDefaultAsync(s => s.Id == req.ServiceId && s.IsActive);
        if (service is null)
            return UnprocessableEntity(new { message = "Selected service was not found." });

        Therapist? therapist = null;
        if (req.TherapistId is > 0)
        {
            therapist = await db.Therapists.FirstOrDefaultAsync(t => t.Id == req.TherapistId && t.IsActive);
            if (therapist is null)
                return UnprocessableEntity(new { message = "Selected therapist was not found." });
        }

        var slotKey = $"{start.Hours:D2}:{start.Minutes:D2}";
        if (!DefaultSlots.Contains(slotKey))
            return UnprocessableEntity(new { message = "Selected time is not available." });

        var conflict = await db.Appointments.AnyAsync(a =>
            a.AppointmentDate == date
            && a.StartTime == start
            && a.Status != "cancelled"
            && (req.TherapistId == null || a.TherapistId == req.TherapistId));

        if (conflict)
            return UnprocessableEntity(new { message = "This slot was just booked. Please choose another time." });

        var appointment = new Appointment
        {
            ServiceId = service.Id,
            TherapistId = therapist?.Id,
            FullName = req.FullName.Trim(),
            Phone = req.Phone.Trim(),
            Email = string.IsNullOrWhiteSpace(req.Email) ? null : req.Email.Trim(),
            AppointmentDate = date,
            StartTime = start,
            Notes = string.IsNullOrWhiteSpace(req.Notes) ? null : req.Notes.Trim(),
            Status = "pending",
            BookingReference = $"SM-{Guid.NewGuid().ToString("N")[..8].ToUpperInvariant()}",
            PreferredLanguage = string.IsNullOrWhiteSpace(req.PreferredLanguage) ? "ar" : req.PreferredLanguage.Trim().ToLowerInvariant()
        };

        db.Appointments.Add(appointment);
        await db.SaveChangesAsync();

        return Ok(new
        {
            id = appointment.Id,
            booking_reference = appointment.BookingReference,
            status = appointment.Status,
            full_name = appointment.FullName,
            appointment_date = appointment.AppointmentDate.ToString("yyyy-MM-dd"),
            start_time = slotKey,
            service_id = appointment.ServiceId,
            therapist_id = appointment.TherapistId,
            message_ar = "تم استلام طلبك بنجاح. سيتواصل معك الفريق قريباً لتأكيد الموعد.",
            message_en = "Your request was received. Our team will contact you soon to confirm."
        });
    }
}

public class CreateAppointmentRequest
{
    public int ServiceId { get; set; }
    public int? TherapistId { get; set; }
    public string FullName { get; set; } = "";
    public string Phone { get; set; } = "";
    public string? Email { get; set; }
    public string AppointmentDate { get; set; } = "";
    public string StartTime { get; set; } = "";
    public string? Notes { get; set; }
    public string? PreferredLanguage { get; set; }
}
