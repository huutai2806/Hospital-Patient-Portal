using HospitalPatientPortal.Api.Data;
using HospitalPatientPortal.Api.Entities;
using HospitalPatientPortal.Api.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HospitalPatientPortal.Api.Repositories;

public class PrescriptionRepository : IPrescriptionRepository
{
    private readonly AppDbContext _context;

    public PrescriptionRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Prescription>> GetByMedicalRecordIdAsync(int medicalRecordId) =>
        await _context.Prescriptions
            .Where(p => p.MedicalRecordId == medicalRecordId)
            .OrderBy(p => p.MedicineName)
            .ToListAsync();

    public async Task<IEnumerable<Prescription>> GetByPatientIdAsync(int patientId) =>
        await _context.Prescriptions
            .Include(p => p.MedicalRecord)
            .Where(p => p.MedicalRecord.PatientId == patientId)
            .OrderByDescending(p => p.MedicalRecord.CreatedAt)
            .ToListAsync();

    public async Task<Prescription?> GetByIdAsync(int id) =>
        await _context.Prescriptions
            .Include(p => p.MedicalRecord)
            .ThenInclude(m => m.Patient)
            .ThenInclude(p => p.User)
            .FirstOrDefaultAsync(p => p.Id == id);

    public async Task<Prescription> AddAsync(Prescription prescription)
    {
        _context.Prescriptions.Add(prescription);
        await _context.SaveChangesAsync();
        return prescription;
    }

    public async Task UpdateAsync(Prescription prescription)
    {
        _context.Prescriptions.Update(prescription);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Prescription prescription)
    {
        _context.Prescriptions.Remove(prescription);
        await _context.SaveChangesAsync();
    }
}
