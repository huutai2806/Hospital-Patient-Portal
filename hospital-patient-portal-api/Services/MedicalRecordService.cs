using AutoMapper;
using HospitalPatientPortal.Api.DTOs.MedicalRecords;
using HospitalPatientPortal.Api.Entities;
using HospitalPatientPortal.Api.Helpers;
using HospitalPatientPortal.Api.Interfaces;

namespace HospitalPatientPortal.Api.Services;

public class MedicalRecordService : IMedicalRecordService
{
    private readonly IMedicalRecordRepository _medicalRecordRepository;
    private readonly IPatientRepository _patientRepository;
    private readonly IDoctorRepository _doctorRepository;
    private readonly IMapper _mapper;

    public MedicalRecordService(
        IMedicalRecordRepository medicalRecordRepository,
        IPatientRepository patientRepository,
        IDoctorRepository doctorRepository,
        IMapper mapper)
    {
        _medicalRecordRepository = medicalRecordRepository;
        _patientRepository = patientRepository;
        _doctorRepository = doctorRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<MedicalRecordResponseDto>> GetAllAsync(int userId, string role)
    {
        IEnumerable<MedicalRecord> records = role switch
        {
            Roles.Admin => await _medicalRecordRepository.GetAllAsync(),
            Roles.Doctor => await GetDoctorRecordsAsync(userId),
            _ => await GetPatientRecordsAsync(userId)
        };

        return _mapper.Map<IEnumerable<MedicalRecordResponseDto>>(records);
    }

    public async Task<MedicalRecordResponseDto?> GetByIdAsync(int id, int userId, string role)
    {
        var record = await _medicalRecordRepository.GetByIdAsync(id);
        if (record is null) return null;

        if (!await CanAccessAsync(record, userId, role))
            throw new UnauthorizedAccessException("You are not allowed to view this medical record.");

        return _mapper.Map<MedicalRecordResponseDto>(record);
    }

    public async Task<IEnumerable<MedicalRecordResponseDto>> GetByPatientIdAsync(int patientId, int userId, string role)
    {
        if (role == Roles.Patient)
        {
            var patient = await _patientRepository.GetByUserIdAsync(userId)
                ?? throw new UnauthorizedAccessException("Patient profile not found.");

            if (patient.Id != patientId)
                throw new UnauthorizedAccessException("You are not allowed to view these medical records.");
        }

        var records = await _medicalRecordRepository.GetByPatientIdAsync(patientId);
        return _mapper.Map<IEnumerable<MedicalRecordResponseDto>>(records);
    }

    public async Task<MedicalRecordResponseDto> CreateAsync(MedicalRecordCreateDto dto, int userId, string role)
    {
        var patient = await _patientRepository.GetByIdAsync(dto.PatientId)
            ?? throw new InvalidOperationException("Patient not found.");

        var doctorId = await ResolveDoctorIdAsync(dto.DoctorId, userId, role);

        var doctor = await _doctorRepository.GetByIdAsync(doctorId);
        if (doctor is null || !doctor.IsActive)
            throw new InvalidOperationException("Selected doctor is not available.");

        var now = DateTime.UtcNow;
        var record = new MedicalRecord
        {
            PatientId = patient.Id,
            DoctorId = doctor.Id,
            DiseaseName = dto.DiseaseName.Trim(),
            Symptoms = dto.Symptoms.Trim(),
            Diagnosis = dto.Diagnosis.Trim(),
            TreatmentPlan = dto.TreatmentPlan.Trim(),
            Notes = dto.Notes?.Trim(),
            CreatedAt = now,
            UpdatedAt = now
        };

        await _medicalRecordRepository.AddAsync(record);

        var created = await _medicalRecordRepository.GetByIdAsync(record.Id);
        return _mapper.Map<MedicalRecordResponseDto>(created);
    }

    public async Task<MedicalRecordResponseDto?> UpdateAsync(int id, MedicalRecordUpdateDto dto, int userId, string role)
    {
        var record = await _medicalRecordRepository.GetByIdAsync(id);
        if (record is null) return null;

        if (role is not (Roles.Admin or Roles.Doctor))
            throw new UnauthorizedAccessException("You are not allowed to update medical records.");

        if (role == Roles.Doctor)
        {
            var doctor = await _doctorRepository.GetByUserIdAsync(userId)
                ?? throw new UnauthorizedAccessException("Doctor profile not found.");

            if (record.DoctorId != doctor.Id)
                throw new UnauthorizedAccessException("You are not allowed to update this medical record.");
        }

        if (!string.IsNullOrWhiteSpace(dto.DiseaseName))
            record.DiseaseName = dto.DiseaseName.Trim();
        if (!string.IsNullOrWhiteSpace(dto.Symptoms))
            record.Symptoms = dto.Symptoms.Trim();
        if (!string.IsNullOrWhiteSpace(dto.Diagnosis))
            record.Diagnosis = dto.Diagnosis.Trim();
        if (!string.IsNullOrWhiteSpace(dto.TreatmentPlan))
            record.TreatmentPlan = dto.TreatmentPlan.Trim();
        if (dto.Notes is not null)
            record.Notes = dto.Notes.Trim();

        record.UpdatedAt = DateTime.UtcNow;
        await _medicalRecordRepository.UpdateAsync(record);

        var updated = await _medicalRecordRepository.GetByIdAsync(id);
        return _mapper.Map<MedicalRecordResponseDto>(updated);
    }

    public async Task<bool> DeleteAsync(int id, int userId, string role)
    {
        if (role != Roles.Admin)
            throw new UnauthorizedAccessException("Only administrators can delete medical records.");

        var record = await _medicalRecordRepository.GetByIdAsync(id);
        if (record is null) return false;

        await _medicalRecordRepository.DeleteAsync(record);
        return true;
    }

    private async Task<IEnumerable<MedicalRecord>> GetPatientRecordsAsync(int userId)
    {
        var patient = await _patientRepository.GetByUserIdAsync(userId)
            ?? throw new UnauthorizedAccessException("Patient profile not found.");

        return await _medicalRecordRepository.GetByPatientIdAsync(patient.Id);
    }

    private async Task<IEnumerable<MedicalRecord>> GetDoctorRecordsAsync(int userId)
    {
        var doctor = await _doctorRepository.GetByUserIdAsync(userId)
            ?? throw new UnauthorizedAccessException("Doctor profile not found.");

        return await _medicalRecordRepository.GetByDoctorIdAsync(doctor.Id);
    }

    private async Task<int> ResolveDoctorIdAsync(int? doctorId, int userId, string role)
    {
        if (role == Roles.Doctor)
        {
            var doctor = await _doctorRepository.GetByUserIdAsync(userId)
                ?? throw new UnauthorizedAccessException("Doctor profile not found.");
            return doctor.Id;
        }

        if (!doctorId.HasValue)
            throw new InvalidOperationException("Doctor is required.");

        return doctorId.Value;
    }

    private async Task<bool> CanAccessAsync(MedicalRecord record, int userId, string role)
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
