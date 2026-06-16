namespace HospitalPatientPortal.Api.Entities;

public class Appointment
{
    public int Id { get; set; }
    public int PatientId { get; set; }
    public int DoctorId { get; set; }
    public DateTime AppointmentDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? Note { get; set; }
    public decimal ConsultationFee { get; set; }
    public string PaymentStatus { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }

    public Patient Patient { get; set; } = null!;
    public Doctor Doctor { get; set; } = null!;
    public ICollection<AppointmentHistory> History { get; set; } = new List<AppointmentHistory>();
    public ICollection<Payment> Payments { get; set; } = new List<Payment>();
}
