using HospitalPatientPortal.Api.DTOs.Payments;

namespace HospitalPatientPortal.Api.Interfaces;

public interface IPaymentService
{
    Task<PaymentResponseDto> CreateVNPayPaymentAsync(int appointmentId, int userId, string role, string clientIp);
    Task<PaymentResponseDto?> ProcessVNPayReturnAsync(Dictionary<string, string> queryParams);
    Task<PaymentResponseDto?> GetByAppointmentIdAsync(int appointmentId, int userId, string role);
}
