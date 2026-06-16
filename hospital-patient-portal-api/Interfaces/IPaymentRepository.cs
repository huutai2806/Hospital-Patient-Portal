using HospitalPatientPortal.Api.Entities;

namespace HospitalPatientPortal.Api.Interfaces;

public interface IPaymentRepository
{
    Task<Payment?> GetByIdAsync(int id);
    Task<Payment?> GetByTransactionRefAsync(string transactionRef);
    Task<Payment?> GetLatestByAppointmentIdAsync(int appointmentId);
    Task<IEnumerable<Payment>> GetPaidPaymentsAsync();
    Task<Payment> AddAsync(Payment payment);
    Task UpdateAsync(Payment payment);
}
