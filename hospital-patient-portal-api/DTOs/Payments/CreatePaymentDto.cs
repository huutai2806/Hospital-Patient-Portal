using System.ComponentModel.DataAnnotations;

namespace HospitalPatientPortal.Api.DTOs.Payments;

public class CreatePaymentDto
{
    [Required]
    public int AppointmentId { get; set; }
}
