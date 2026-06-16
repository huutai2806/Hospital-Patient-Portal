using AutoMapper;
using HospitalPatientPortal.Api.DTOs.Prescriptions;
using HospitalPatientPortal.Api.Entities;
using HospitalPatientPortal.Api.Helpers;
using HospitalPatientPortal.Api.Interfaces;

namespace HospitalPatientPortal.Api.Services;

public class PrescriptionService : IPrescriptionService
{
    private readonly IPrescriptionRepository _prescriptionRepository;
    private readonly IMedicalRecordRepository _medicalRecordRepository;
    private readonly IDoctorRepository _doctorRepository;
    private readonly IMapper _mapper;

    public PrescriptionService(
        IPrescriptionRepository prescriptionRepository,
        IMedicalRecordRepository medicalRecordRepository,
        IDoctorRepository doctorRepository,
        IMapper mapper)
    {
        _prescriptionRepository = prescriptionRepository;
        _medicalRecordRepository = medicalRecordRepository;
        _doctorRepository = doctorRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<PrescriptionResponseDto>> GetByMedicalRecordIdAsync(
        int medicalRecordId, int userId, string role)
    {
        var record = await _medicalRecordRepository.GetByIdAsync(medicalRecordId)
            ?? throw new KeyNotFoundException("Medical record not found.");

        if (!await CanAccessRecordAsync(record, userId, role))
            throw new UnauthorizedAccessException("You are not allowed to view these prescriptions.");

        var prescriptions = await _prescriptionRepository.GetByMedicalRecordIdAsync(medicalRecordId);
        return _mapper.Map<IEnumerable<PrescriptionResponseDto>>(prescriptions);
    }

    public async Task<PrescriptionResponseDto> CreateAsync(PrescriptionCreateDto dto, int userId, string role)
    {
        if (role is not (Roles.Admin or Roles.Doctor))
            throw new UnauthorizedAccessException("You are not allowed to create prescriptions.");

        var record = await _medicalRecordRepository.GetByIdAsync(dto.MedicalRecordId)
            ?? throw new InvalidOperationException("Medical record not found.");

        if (role == Roles.Doctor)
        {
            var doctor = await _doctorRepository.GetByUserIdAsync(userId)
                ?? throw new UnauthorizedAccessException("Doctor profile not found.");

            if (record.DoctorId != doctor.Id)
                throw new UnauthorizedAccessException("You are not allowed to add prescriptions to this record.");
        }

        var prescription = new Prescription
        {
            MedicalRecordId = record.Id,
            MedicineName = dto.MedicineName.Trim(),
            Dosage = dto.Dosage.Trim(),
            Frequency = dto.Frequency.Trim(),
            Duration = dto.Duration.Trim(),
            Instructions = dto.Instructions?.Trim()
        };

        await _prescriptionRepository.AddAsync(prescription);
        return _mapper.Map<PrescriptionResponseDto>(prescription);
    }

    public async Task<PrescriptionResponseDto?> UpdateAsync(int id, PrescriptionUpdateDto dto, int userId, string role)
    {
        if (role is not (Roles.Admin or Roles.Doctor))
            throw new UnauthorizedAccessException("You are not allowed to update prescriptions.");

        var prescription = await _prescriptionRepository.GetByIdAsync(id);
        if (prescription is null) return null;

        var record = prescription.MedicalRecord;
        if (role == Roles.Doctor)
        {
            var doctor = await _doctorRepository.GetByUserIdAsync(userId)
                ?? throw new UnauthorizedAccessException("Doctor profile not found.");

            if (record.DoctorId != doctor.Id)
                throw new UnauthorizedAccessException("You are not allowed to update this prescription.");
        }

        if (!string.IsNullOrWhiteSpace(dto.MedicineName))
            prescription.MedicineName = dto.MedicineName.Trim();
        if (!string.IsNullOrWhiteSpace(dto.Dosage))
            prescription.Dosage = dto.Dosage.Trim();
        if (!string.IsNullOrWhiteSpace(dto.Frequency))
            prescription.Frequency = dto.Frequency.Trim();
        if (!string.IsNullOrWhiteSpace(dto.Duration))
            prescription.Duration = dto.Duration.Trim();
        if (dto.Instructions is not null)
            prescription.Instructions = dto.Instructions.Trim();

        await _prescriptionRepository.UpdateAsync(prescription);
        return _mapper.Map<PrescriptionResponseDto>(prescription);
    }

    public async Task<bool> DeleteAsync(int id, int userId, string role)
    {
        if (role != Roles.Admin)
            throw new UnauthorizedAccessException("Only administrators can delete prescriptions.");

        var prescription = await _prescriptionRepository.GetByIdAsync(id);
        if (prescription is null) return false;

        await _prescriptionRepository.DeleteAsync(prescription);
        return true;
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
