using System.ComponentModel.DataAnnotations;

namespace HospitalPatientPortal.Api.DTOs.MedicalRecords;

public class MedicalRecordUpdateDto
{
    [MaxLength(200)]
    public string? DiseaseName { get; set; }

    [MaxLength(1000)]
    public string? Symptoms { get; set; }

    [MaxLength(1000)]
    public string? Diagnosis { get; set; }

    [MaxLength(1000)]
    public string? TreatmentPlan { get; set; }

    [MaxLength(2000)]
    public string? Notes { get; set; }
}
