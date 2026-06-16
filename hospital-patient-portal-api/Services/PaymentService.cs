using HospitalPatientPortal.Api.DTOs.Payments;
using HospitalPatientPortal.Api.Entities;
using HospitalPatientPortal.Api.Helpers;
using HospitalPatientPortal.Api.Interfaces;

namespace HospitalPatientPortal.Api.Services;

public class PaymentService : IPaymentService
{
    private readonly IPaymentRepository _paymentRepository;
    private readonly IAppointmentRepository _appointmentRepository;
    private readonly IPatientRepository _patientRepository;
    private readonly IVNPayService _vnPayService;

    public PaymentService(
        IPaymentRepository paymentRepository,
        IAppointmentRepository appointmentRepository,
        IPatientRepository patientRepository,
        IVNPayService vnPayService)
    {
        _paymentRepository = paymentRepository;
        _appointmentRepository = appointmentRepository;
        _patientRepository = patientRepository;
        _vnPayService = vnPayService;
    }

    public async Task<PaymentResponseDto> CreateVNPayPaymentAsync(
        int appointmentId, int userId, string role, string clientIp)
    {
        if (role != Roles.Patient)
            throw new UnauthorizedAccessException("Only patients can create payments.");

        var appointment = await _appointmentRepository.GetByIdAsync(appointmentId)
            ?? throw new InvalidOperationException("Appointment not found.");

        if (appointment.Patient.UserId != userId)
            throw new UnauthorizedAccessException("You are not allowed to pay for this appointment.");

        if (appointment.Status != AppointmentStatuses.Approved)
            throw new InvalidOperationException("Only approved appointments can be paid.");

        if (appointment.PaymentStatus == PaymentStatuses.Paid)
            throw new InvalidOperationException("This appointment has already been paid.");

        if (appointment.ConsultationFee <= 0)
            throw new InvalidOperationException("Consultation fee is not set.");

        var transactionRef = $"{appointmentId}{DateTime.UtcNow:yyyyMMddHHmmss}";
        var payment = new Payment
        {
            AppointmentId = appointment.Id,
            PatientId = appointment.PatientId,
            Amount = appointment.ConsultationFee,
            Status = PaymentStatuses.Pending,
            Provider = "VNPay",
            TransactionRef = transactionRef,
            CreatedAt = DateTime.UtcNow
        };

        await _paymentRepository.AddAsync(payment);

        appointment.PaymentStatus = PaymentStatuses.Pending;
        await _appointmentRepository.UpdateAsync(appointment);

        var paymentUrl = _vnPayService.CreatePaymentUrl(
            transactionRef,
            payment.Amount,
            $"Thanh toan lich kham #{appointment.Id}",
            clientIp);

        return MapToDto(payment, paymentUrl);
    }

    public async Task<PaymentResponseDto?> ProcessVNPayReturnAsync(Dictionary<string, string> queryParams)
    {
        if (!_vnPayService.ValidateReturn(queryParams, out var transactionRef, out var responseCode))
            throw new InvalidOperationException("Invalid VNPay signature.");

        var payment = await _paymentRepository.GetByTransactionRefAsync(transactionRef);
        if (payment is null) return null;

        payment.ResponseCode = responseCode;
        payment.VnpayTransactionNo = queryParams.GetValueOrDefault("vnp_TransactionNo");

        if (responseCode == "00")
        {
            payment.Status = PaymentStatuses.Paid;
            payment.PaidAt = DateTime.UtcNow;
            payment.Appointment.PaymentStatus = PaymentStatuses.Paid;
            await _appointmentRepository.UpdateAsync(payment.Appointment);
        }
        else
        {
            payment.Status = PaymentStatuses.Failed;
            payment.Appointment.PaymentStatus = PaymentStatuses.Failed;
            await _appointmentRepository.UpdateAsync(payment.Appointment);
        }

        await _paymentRepository.UpdateAsync(payment);
        return MapToDto(payment);
    }

    public async Task<PaymentResponseDto?> GetByAppointmentIdAsync(int appointmentId, int userId, string role)
    {
        var appointment = await _appointmentRepository.GetByIdAsync(appointmentId);
        if (appointment is null) return null;

        if (role == Roles.Patient && appointment.Patient.UserId != userId)
            throw new UnauthorizedAccessException("You are not allowed to view this payment.");

        var payment = await _paymentRepository.GetLatestByAppointmentIdAsync(appointmentId);
        return payment is null ? null : MapToDto(payment);
    }

    private static PaymentResponseDto MapToDto(Payment payment, string? paymentUrl = null) =>
        new()
        {
            Id = payment.Id,
            AppointmentId = payment.AppointmentId,
            Amount = payment.Amount,
            Status = payment.Status,
            Provider = payment.Provider,
            TransactionRef = payment.TransactionRef,
            PaymentUrl = paymentUrl,
            CreatedAt = payment.CreatedAt,
            PaidAt = payment.PaidAt
        };
}
