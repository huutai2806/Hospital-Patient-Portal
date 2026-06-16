using HospitalPatientPortal.Api.Data;
using HospitalPatientPortal.Api.Entities;
using HospitalPatientPortal.Api.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HospitalPatientPortal.Api.Repositories;

public class LabResultRepository : ILabResultRepository
{
    private readonly AppDbContext _context;

    public LabResultRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<LabResult>> GetByMedicalRecordIdAsync(int medicalRecordId) =>
        await _context.LabResults
            .Where(l => l.MedicalRecordId == medicalRecordId)
            .OrderByDescending(l => l.TestDate)
            .ToListAsync();

    public async Task<IEnumerable<LabResult>> GetByPatientIdAsync(int patientId) =>
        await _context.LabResults
            .Include(l => l.MedicalRecord)
            .Where(l => l.MedicalRecord.PatientId == patientId)
            .OrderByDescending(l => l.TestDate)
            .ToListAsync();

    public async Task<LabResult?> GetByIdAsync(int id) =>
        await _context.LabResults
            .Include(l => l.MedicalRecord)
            .ThenInclude(m => m.Patient)
            .ThenInclude(p => p.User)
            .FirstOrDefaultAsync(l => l.Id == id);

    public async Task<LabResult> AddAsync(LabResult labResult)
    {
        _context.LabResults.Add(labResult);
        await _context.SaveChangesAsync();
        return labResult;
    }

    public async Task UpdateAsync(LabResult labResult)
    {
        _context.LabResults.Update(labResult);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(LabResult labResult)
    {
        _context.LabResults.Remove(labResult);
        await _context.SaveChangesAsync();
    }
}
