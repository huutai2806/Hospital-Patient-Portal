namespace HospitalPatientPortal.Api.DTOs.Appointments;

public class AppointmentHistoryDto
{
    public int Id { get; set; }
    public int AppointmentId { get; set; }
    public string PerformedByName { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;
    public string? OldStatus { get; set; }
    public string? NewStatus { get; set; }
    public string? Note { get; set; }
    public DateTime CreatedAt { get; set; }
}
