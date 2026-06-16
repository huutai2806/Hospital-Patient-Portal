namespace HospitalPatientPortal.Api.Entities;

public class AppointmentHistory
{
    public int Id { get; set; }
    public int AppointmentId { get; set; }
    public int PerformedByUserId { get; set; }
    public string Action { get; set; } = string.Empty;
    public string? OldStatus { get; set; }
    public string? NewStatus { get; set; }
    public string? Note { get; set; }
    public DateTime CreatedAt { get; set; }

    public Appointment Appointment { get; set; } = null!;
    public User PerformedByUser { get; set; } = null!;
}
