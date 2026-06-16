namespace HospitalPatientPortal.Api.DTOs.Prescriptions;

public class PrescriptionResponseDto
{
    public int Id { get; set; }
    public int MedicalRecordId { get; set; }
    public string MedicineName { get; set; } = string.Empty;
    public string Dosage { get; set; } = string.Empty;
    public string Frequency { get; set; } = string.Empty;
    public string Duration { get; set; } = string.Empty;
    public string? Instructions { get; set; }
}
