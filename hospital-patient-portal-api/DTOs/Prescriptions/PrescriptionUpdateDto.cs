using System.ComponentModel.DataAnnotations;

namespace HospitalPatientPortal.Api.DTOs.Prescriptions;

public class PrescriptionUpdateDto
{
    [MaxLength(200)]
    public string? MedicineName { get; set; }

    [MaxLength(100)]
    public string? Dosage { get; set; }

    [MaxLength(100)]
    public string? Frequency { get; set; }

    [MaxLength(100)]
    public string? Duration { get; set; }

    [MaxLength(500)]
    public string? Instructions { get; set; }
}
