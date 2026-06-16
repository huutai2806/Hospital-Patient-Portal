using HospitalPatientPortal.Api.Entities;

namespace HospitalPatientPortal.Api.Interfaces;

public interface IPrescriptionRepository
{
    Task<IEnumerable<Prescription>> GetByMedicalRecordIdAsync(int medicalRecordId);
    Task<IEnumerable<Prescription>> GetByPatientIdAsync(int patientId);
    Task<Prescription?> GetByIdAsync(int id);
    Task<Prescription> AddAsync(Prescription prescription);
    Task UpdateAsync(Prescription prescription);
    Task DeleteAsync(Prescription prescription);
}
