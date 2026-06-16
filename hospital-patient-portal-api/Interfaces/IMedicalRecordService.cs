using HospitalPatientPortal.Api.DTOs.MedicalRecords;

namespace HospitalPatientPortal.Api.Interfaces;

public interface IMedicalRecordService
{
    Task<IEnumerable<MedicalRecordResponseDto>> GetAllAsync(int userId, string role);
    Task<MedicalRecordResponseDto?> GetByIdAsync(int id, int userId, string role);
    Task<IEnumerable<MedicalRecordResponseDto>> GetByPatientIdAsync(int patientId, int userId, string role);
    Task<MedicalRecordResponseDto> CreateAsync(MedicalRecordCreateDto dto, int userId, string role);
    Task<MedicalRecordResponseDto?> UpdateAsync(int id, MedicalRecordUpdateDto dto, int userId, string role);
    Task<bool> DeleteAsync(int id, int userId, string role);
}
