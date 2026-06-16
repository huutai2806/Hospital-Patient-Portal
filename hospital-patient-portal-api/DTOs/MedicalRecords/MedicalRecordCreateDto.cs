using System.ComponentModel.DataAnnotations;

namespace HospitalPatientPortal.Api.DTOs.MedicalRecords;

public class MedicalRecordCreateDto
{
    [Required]
    public int PatientId { get; set; }

    public int? DoctorId { get; set; }

    [Required]
    [MaxLength(200)]
    public string DiseaseName { get; set; } = string.Empty;

    [Required]
    [MaxLength(1000)]
    public string Symptoms { get; set; } = string.Empty;

    [Required]
    [MaxLength(1000)]
    public string Diagnosis { get; set; } = string.Empty;

    [Required]
    [MaxLength(1000)]
    public string TreatmentPlan { get; set; } = string.Empty;

    [MaxLength(2000)]
    public string? Notes { get; set; }
}
