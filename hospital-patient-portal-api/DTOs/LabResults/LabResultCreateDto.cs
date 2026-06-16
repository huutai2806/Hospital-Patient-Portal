using System.ComponentModel.DataAnnotations;

namespace HospitalPatientPortal.Api.DTOs.LabResults;

public class LabResultCreateDto
{
    [Required]
    public int MedicalRecordId { get; set; }

    [Required]
    [MaxLength(200)]
    public string TestName { get; set; } = string.Empty;

    [Required]
    [MaxLength(500)]
    public string Result { get; set; } = string.Empty;

    [Required]
    [MaxLength(200)]
    public string ReferenceRange { get; set; } = string.Empty;

    [Required]
    public DateTime TestDate { get; set; }
}
