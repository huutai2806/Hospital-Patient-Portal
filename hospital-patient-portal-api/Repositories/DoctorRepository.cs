using HospitalPatientPortal.Api.Data;
using HospitalPatientPortal.Api.Entities;
using HospitalPatientPortal.Api.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HospitalPatientPortal.Api.Repositories;

public class DoctorRepository : IDoctorRepository
{
    private readonly AppDbContext _context;

    public DoctorRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Doctor>> GetAllAsync(bool activeOnly)
    {
        var query = _context.Doctors.AsQueryable();
        if (activeOnly)
            query = query.Where(d => d.IsActive);

        return await query.OrderBy(d => d.FullName).ToListAsync();
    }

    public async Task<Doctor?> GetByIdAsync(int id) =>
        await _context.Doctors.FirstOrDefaultAsync(d => d.Id == id);

    public async Task<Doctor?> GetByUserIdAsync(int userId) =>
        await _context.Doctors.FirstOrDefaultAsync(d => d.UserId == userId);

    public async Task<Doctor> AddAsync(Doctor doctor)
    {
        _context.Doctors.Add(doctor);
        await _context.SaveChangesAsync();
        return doctor;
    }

    public async Task UpdateAsync(Doctor doctor)
    {
        _context.Doctors.Update(doctor);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> HasAppointmentsAsync(int doctorId) =>
        await _context.Appointments.AnyAsync(a => a.DoctorId == doctorId);
}
