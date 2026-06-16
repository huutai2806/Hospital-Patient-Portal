using System.ComponentModel.DataAnnotations;

namespace HospitalPatientPortal.Api.DTOs.Doctors;

public class UpdateDoctorDto
{
    [Required]
    [MaxLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Specialty { get; set; } = string.Empty;

    [MaxLength(20)]
    public string? Phone { get; set; }

    public bool IsActive { get; set; } = true;
}
