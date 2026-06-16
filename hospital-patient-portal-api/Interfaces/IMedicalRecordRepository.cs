using HospitalPatientPortal.Api.Entities;

namespace HospitalPatientPortal.Api.Interfaces;

public interface IMedicalRecordRepository
{
    Task<IEnumerable<MedicalRecord>> GetAllAsync();
    Task<IEnumerable<MedicalRecord>> GetByPatientIdAsync(int patientId);
    Task<IEnumerable<MedicalRecord>> GetByDoctorIdAsync(int doctorId);
    Task<MedicalRecord?> GetByIdAsync(int id);
    Task<MedicalRecord> AddAsync(MedicalRecord medicalRecord);
    Task UpdateAsync(MedicalRecord medicalRecord);
    Task DeleteAsync(MedicalRecord medicalRecord);
}
