using System.ComponentModel.DataAnnotations;

namespace HospitalPatientPortal.Api.DTOs.Prescriptions;

public class PrescriptionCreateDto
{
    [Required]
    public int MedicalRecordId { get; set; }

    [Required]
    [MaxLength(200)]
    public string MedicineName { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Dosage { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Frequency { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Duration { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Instructions { get; set; }
}
