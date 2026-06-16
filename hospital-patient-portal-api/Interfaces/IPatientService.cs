using HospitalPatientPortal.Api.DTOs.Patients;

namespace HospitalPatientPortal.Api.Interfaces;

public interface IPatientService
{
    Task<IEnumerable<PatientSummaryDto>> GetAllSummariesAsync();
    Task<PatientProfileDto?> GetByIdAsync(int id);
    Task<PatientProfileDto?> GetProfileAsync(int userId);
    Task<PatientProfileDto?> UpdateProfileAsync(int userId, UpdatePatientProfileDto dto);
}
