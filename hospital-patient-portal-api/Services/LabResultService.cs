using AutoMapper;
using HospitalPatientPortal.Api.DTOs.LabResults;
using HospitalPatientPortal.Api.Entities;
using HospitalPatientPortal.Api.Helpers;
using HospitalPatientPortal.Api.Interfaces;

namespace HospitalPatientPortal.Api.Services;

public class LabResultService : ILabResultService
{
    private readonly ILabResultRepository _labResultRepository;
    private readonly IMedicalRecordRepository _medicalRecordRepository;
    private readonly IDoctorRepository _doctorRepository;
    private readonly IWebHostEnvironment _environment;
    private readonly IMapper _mapper;

    public LabResultService(
        ILabResultRepository labResultRepository,
        IMedicalRecordRepository medicalRecordRepository,
        IDoctorRepository doctorRepository,
        IWebHostEnvironment environment,
        IMapper mapper)
    {
        _labResultRepository = labResultRepository;
        _medicalRecordRepository = medicalRecordRepository;
        _doctorRepository = doctorRepository;
        _environment = environment;
        _mapper = mapper;
    }

    public async Task<IEnumerable<LabResultResponseDto>> GetByMedicalRecordIdAsync(
        int medicalRecordId, int userId, string role)
    {
        var record = await _medicalRecordRepository.GetByIdAsync(medicalRecordId)
            ?? throw new KeyNotFoundException("Medical record not found.");

        if (!await CanAccessRecordAsync(record, userId, role))
            throw new UnauthorizedAccessException("You are not allowed to view these lab results.");

        var results = await _labResultRepository.GetByMedicalRecordIdAsync(medicalRecordId);
        return results.Select(MapToDto);
    }

    public async Task<LabResultResponseDto> CreateAsync(LabResultCreateDto dto, int userId, string role)
    {
        if (role is not (Roles.Admin or Roles.Doctor))
            throw new UnauthorizedAccessException("You are not allowed to create lab results.");

        var record = await _medicalRecordRepository.GetByIdAsync(dto.MedicalRecordId)
            ?? throw new InvalidOperationException("Medical record not found.");

        if (role == Roles.Doctor)
        {
            var doctor = await _doctorRepository.GetByUserIdAsync(userId)
                ?? throw new UnauthorizedAccessException("Doctor profile not found.");

            if (record.DoctorId != doctor.Id)
                throw new UnauthorizedAccessException("You are not allowed to add lab results to this record.");
        }

        var labResult = new LabResult
        {
            MedicalRecordId = record.Id,
            TestName = dto.TestName.Trim(),
            Result = dto.Result.Trim(),
            ReferenceRange = dto.ReferenceRange.Trim(),
            TestDate = dto.TestDate
        };

        await _labResultRepository.AddAsync(labResult);
        return MapToDto(labResult);
    }

    public async Task<LabResultResponseDto?> UploadReportAsync(int id, IFormFile file, int userId, string role)
    {
        if (role is not (Roles.Admin or Roles.Doctor))
            throw new UnauthorizedAccessException("You are not allowed to upload lab reports.");

        var labResult = await _labResultRepository.GetByIdAsync(id);
        if (labResult is null) return null;

        if (!await CanAccessRecordAsync(labResult.MedicalRecord, userId, role))
            throw new UnauthorizedAccessException("You are not allowed to upload to this lab result.");

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (extension is not (".pdf" or ".png" or ".jpg" or ".jpeg"))
            throw new InvalidOperationException("Only PDF or image files are allowed.");

        var uploadsDir = Path.Combine(_environment.WebRootPath, "uploads", "lab-reports");
        Directory.CreateDirectory(uploadsDir);

        var storedName = $"{id}_{Guid.NewGuid():N}{extension}";
        var filePath = Path.Combine(uploadsDir, storedName);

        await using var stream = new FileStream(filePath, FileMode.Create);
        await file.CopyToAsync(stream);

        labResult.ReportFileName = storedName;
        await _labResultRepository.UpdateAsync(labResult);
        return MapToDto(labResult);
    }

    public async Task<(byte[] Content, string ContentType, string FileName)?> DownloadReportAsync(
        int id, int userId, string role)
    {
        var labResult = await _labResultRepository.GetByIdAsync(id);
        if (labResult is null || string.IsNullOrWhiteSpace(labResult.ReportFileName))
            return null;

        if (!await CanAccessRecordAsync(labResult.MedicalRecord, userId, role))
            throw new UnauthorizedAccessException("You are not allowed to download this report.");

        var filePath = Path.Combine(_environment.WebRootPath, "uploads", "lab-reports", labResult.ReportFileName);
        if (!File.Exists(filePath))
            return null;

        var content = await File.ReadAllBytesAsync(filePath);
        var contentType = labResult.ReportFileName.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase)
            ? "application/pdf"
            : "application/octet-stream";

        return (content, contentType, labResult.ReportFileName);
    }

    public async Task<bool> DeleteAsync(int id, int userId, string role)
    {
        if (role != Roles.Admin)
            throw new UnauthorizedAccessException("Only administrators can delete lab results.");

        var labResult = await _labResultRepository.GetByIdAsync(id);
        if (labResult is null) return false;

        await _labResultRepository.DeleteAsync(labResult);
        return true;
    }

    private LabResultResponseDto MapToDto(LabResult labResult)
    {
        var dto = _mapper.Map<LabResultResponseDto>(labResult);
        if (!string.IsNullOrWhiteSpace(labResult.ReportFileName))
            dto.ReportFileUrl = $"/uploads/lab-reports/{labResult.ReportFileName}";
        return dto;
    }

    private async Task<bool> CanAccessRecordAsync(MedicalRecord record, int userId, string role)
    {
        if (role == Roles.Admin) return true;

        if (role == Roles.Patient)
            return record.Patient.UserId == userId;

        if (role == Roles.Doctor)
        {
            var doctor = await _doctorRepository.GetByUserIdAsync(userId);
            return doctor is not null && record.DoctorId == doctor.Id;
        }

        return false;
    }
}
