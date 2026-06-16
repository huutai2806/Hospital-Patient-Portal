using HospitalPatientPortal.Api.Data;
using HospitalPatientPortal.Api.Entities;
using HospitalPatientPortal.Api.Helpers;
using HospitalPatientPortal.Api.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HospitalPatientPortal.Api.Repositories;

public class PaymentRepository : IPaymentRepository
{
    private readonly AppDbContext _context;

    public PaymentRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Payment?> GetByIdAsync(int id) =>
        await _context.Payments
            .Include(p => p.Appointment)
            .FirstOrDefaultAsync(p => p.Id == id);

    public async Task<Payment?> GetByTransactionRefAsync(string transactionRef) =>
        await _context.Payments
            .Include(p => p.Appointment)
            .FirstOrDefaultAsync(p => p.TransactionRef == transactionRef);

    public async Task<Payment?> GetLatestByAppointmentIdAsync(int appointmentId) =>
        await _context.Payments
            .Where(p => p.AppointmentId == appointmentId)
            .OrderByDescending(p => p.CreatedAt)
            .FirstOrDefaultAsync();

    public async Task<IEnumerable<Payment>> GetPaidPaymentsAsync() =>
        await _context.Payments
            .Where(p => p.Status == PaymentStatuses.Paid)
            .ToListAsync();

    public async Task<Payment> AddAsync(Payment payment)
    {
        _context.Payments.Add(payment);
        await _context.SaveChangesAsync();
        return payment;
    }

    public async Task UpdateAsync(Payment payment)
    {
        _context.Payments.Update(payment);
        await _context.SaveChangesAsync();
    }
}
