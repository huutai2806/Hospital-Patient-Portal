using HospitalPatientPortal.Api.DTOs.LabResults;
using Microsoft.AspNetCore.Http;

namespace HospitalPatientPortal.Api.Interfaces;

public interface ILabResultService
{
    Task<IEnumerable<LabResultResponseDto>> GetByMedicalRecordIdAsync(int medicalRecordId, int userId, string role);
    Task<LabResultResponseDto> CreateAsync(LabResultCreateDto dto, int userId, string role);
    Task<LabResultResponseDto?> UploadReportAsync(int id, IFormFile file, int userId, string role);
    Task<(byte[] Content, string ContentType, string FileName)?> DownloadReportAsync(int id, int userId, string role);
    Task<bool> DeleteAsync(int id, int userId, string role);
}
