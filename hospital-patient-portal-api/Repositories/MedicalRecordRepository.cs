using HospitalPatientPortal.Api.Data;
using HospitalPatientPortal.Api.Entities;
using HospitalPatientPortal.Api.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HospitalPatientPortal.Api.Repositories;

public class MedicalRecordRepository : IMedicalRecordRepository
{
    private readonly AppDbContext _context;

    public MedicalRecordRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<MedicalRecord>> GetAllAsync() =>
        await _context.MedicalRecords
            .Include(m => m.Patient)
            .ThenInclude(p => p.User)
            .Include(m => m.Doctor)
            .Include(m => m.Prescriptions)
            .Include(m => m.LabResults)
            .OrderByDescending(m => m.CreatedAt)
            .ToListAsync();

    public async Task<IEnumerable<MedicalRecord>> GetByPatientIdAsync(int patientId) =>
        await _context.MedicalRecords
            .Include(m => m.Patient)
            .ThenInclude(p => p.User)
            .Include(m => m.Doctor)
            .Include(m => m.Prescriptions)
            .Include(m => m.LabResults)
            .Where(m => m.PatientId == patientId)
            .OrderByDescending(m => m.CreatedAt)
            .ToListAsync();

    public async Task<IEnumerable<MedicalRecord>> GetByDoctorIdAsync(int doctorId) =>
        await _context.MedicalRecords
            .Include(m => m.Patient)
            .ThenInclude(p => p.User)
            .Include(m => m.Doctor)
            .Include(m => m.Prescriptions)
            .Include(m => m.LabResults)
            .Where(m => m.DoctorId == doctorId)
            .OrderByDescending(m => m.CreatedAt)
            .ToListAsync();

    public async Task<MedicalRecord?> GetByIdAsync(int id) =>
        await _context.MedicalRecords
            .Include(m => m.Patient)
            .ThenInclude(p => p.User)
            .Include(m => m.Doctor)
            .Include(m => m.Prescriptions)
            .Include(m => m.LabResults)
            .FirstOrDefaultAsync(m => m.Id == id);

    public async Task<MedicalRecord> AddAsync(MedicalRecord medicalRecord)
    {
        _context.MedicalRecords.Add(medicalRecord);
        await _context.SaveChangesAsync();
        return medicalRecord;
    }

    public async Task UpdateAsync(MedicalRecord medicalRecord)
    {
        _context.MedicalRecords.Update(medicalRecord);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(MedicalRecord medicalRecord)
    {
        _context.MedicalRecords.Remove(medicalRecord);
        await _context.SaveChangesAsync();
    }
}
