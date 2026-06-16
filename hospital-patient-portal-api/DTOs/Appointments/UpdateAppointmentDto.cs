using System.ComponentModel.DataAnnotations;

namespace HospitalPatientPortal.Api.DTOs.Appointments;

public class UpdateAppointmentDto
{
    public int? DoctorId { get; set; }

    public DateTime? AppointmentDate { get; set; }

    [MaxLength(500)]
    public string? Note { get; set; }

    [MaxLength(20)]
    public string? Status { get; set; }
}
