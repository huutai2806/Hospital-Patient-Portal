using System.ComponentModel.DataAnnotations;

namespace HospitalPatientPortal.Api.DTOs.Appointments;

public class CreateAppointmentDto
{
    [Required]
    public int DoctorId { get; set; }

    [Required]
    public DateTime AppointmentDate { get; set; }

    [MaxLength(500)]
    public string? Note { get; set; }
}
