namespace HospitalPatientPortal.Api.Entities;

public class Payment
{
    public int Id { get; set; }
    public int AppointmentId { get; set; }
    public int PatientId { get; set; }
    public decimal Amount { get; set; }
    public string Status { get; set; } = string.Empty;
    public string Provider { get; set; } = "VNPay";
    public string TransactionRef { get; set; } = string.Empty;
    public string? VnpayTransactionNo { get; set; }
    public string? ResponseCode { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? PaidAt { get; set; }

    public Appointment Appointment { get; set; } = null!;
    public Patient Patient { get; set; } = null!;
}
