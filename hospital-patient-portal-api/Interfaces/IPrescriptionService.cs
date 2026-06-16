using HospitalPatientPortal.Api.DTOs.Prescriptions;

namespace HospitalPatientPortal.Api.Interfaces;

public interface IPrescriptionService
{
    Task<IEnumerable<PrescriptionResponseDto>> GetByMedicalRecordIdAsync(int medicalRecordId, int userId, string role);
    Task<PrescriptionResponseDto> CreateAsync(PrescriptionCreateDto dto, int userId, string role);
    Task<PrescriptionResponseDto?> UpdateAsync(int id, PrescriptionUpdateDto dto, int userId, string role);
    Task<bool> DeleteAsync(int id, int userId, string role);
}
