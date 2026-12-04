namespace Samo.Api.Models;

public class Appointment
{
    public int Id { get; set; }
    public int ServiceId { get; set; }
    public int? TherapistId { get; set; }
    public string FullName { get; set; } = "";
    public string Phone { get; set; } = "";
    public string? Email { get; set; }
    public DateOnly AppointmentDate { get; set; }
    public TimeSpan StartTime { get; set; }
    public string? Notes { get; set; }
    public string Status { get; set; } = "pending";
    public string BookingReference { get; set; } = "";
    public string PreferredLanguage { get; set; } = "ar";
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public ServiceOffering? Service { get; set; }
    public Therapist? Therapist { get; set; }
}
