using HospitalPatientPortal.Api.Entities;

namespace HospitalPatientPortal.Api.Interfaces;

public interface ILabResultRepository
{
    Task<IEnumerable<LabResult>> GetByMedicalRecordIdAsync(int medicalRecordId);
    Task<IEnumerable<LabResult>> GetByPatientIdAsync(int patientId);
    Task<LabResult?> GetByIdAsync(int id);
    Task<LabResult> AddAsync(LabResult labResult);
    Task UpdateAsync(LabResult labResult);
    Task DeleteAsync(LabResult labResult);
}
