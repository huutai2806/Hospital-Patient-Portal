using HospitalPatientPortal.Api.Data;
using HospitalPatientPortal.Api.Entities;
using HospitalPatientPortal.Api.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HospitalPatientPortal.Api.Repositories;

public class AppointmentHistoryRepository : IAppointmentHistoryRepository
{
    private readonly AppDbContext _context;

    public AppointmentHistoryRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(AppointmentHistory history)
    {
        _context.AppointmentHistories.Add(history);
        await _context.SaveChangesAsync();
    }

    public async Task<IEnumerable<AppointmentHistory>> GetByAppointmentIdAsync(int appointmentId) =>
        await _context.AppointmentHistories
            .Include(h => h.PerformedByUser)
            .Where(h => h.AppointmentId == appointmentId)
            .OrderByDescending(h => h.CreatedAt)
            .ToListAsync();

    public async Task<IEnumerable<AppointmentHistory>> GetRecentAsync(int take) =>
        await _context.AppointmentHistories
            .OrderByDescending(h => h.CreatedAt)
            .Take(take)
            .ToListAsync();
}
