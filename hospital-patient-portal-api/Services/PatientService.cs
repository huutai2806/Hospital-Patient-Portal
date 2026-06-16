using AutoMapper;
using HospitalPatientPortal.Api.DTOs.Patients;
using HospitalPatientPortal.Api.Interfaces;

namespace HospitalPatientPortal.Api.Services;

public class PatientService : IPatientService
{
    private readonly IPatientRepository _patientRepository;
    private readonly IUserRepository _userRepository;
    private readonly IMapper _mapper;

    public PatientService(
        IPatientRepository patientRepository,
        IUserRepository userRepository,
        IMapper mapper)
    {
        _patientRepository = patientRepository;
        _userRepository = userRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<PatientSummaryDto>> GetAllSummariesAsync()
    {
        var patients = await _patientRepository.GetAllAsync();
        return patients.Select(p => new PatientSummaryDto
        {
            Id = p.Id,
            FullName = p.User.FullName,
            Email = p.User.Email
        });
    }

    public async Task<PatientProfileDto?> GetByIdAsync(int id)
    {
        var patient = await _patientRepository.GetByIdAsync(id);
        return patient is null ? null : _mapper.Map<PatientProfileDto>(patient);
    }

    public async Task<PatientProfileDto?> GetProfileAsync(int userId)
    {
        var patient = await _patientRepository.GetByUserIdAsync(userId);
        return patient is null ? null : _mapper.Map<PatientProfileDto>(patient);
    }

    public async Task<PatientProfileDto?> UpdateProfileAsync(int userId, UpdatePatientProfileDto dto)
    {
        var patient = await _patientRepository.GetByUserIdAsync(userId);
        if (patient is null) return null;

        patient.DateOfBirth = dto.DateOfBirth;
        patient.Gender = dto.Gender;
        patient.Phone = dto.Phone;
        patient.Address = dto.Address;
        patient.BloodGroup = dto.BloodGroup?.Trim();
        patient.Allergies = dto.Allergies?.Trim();
        patient.ChronicDiseases = dto.ChronicDiseases?.Trim();

        patient.User.FullName = dto.FullName;

        await _userRepository.UpdateAsync(patient.User);
        await _patientRepository.UpdateAsync(patient);

        var updated = await _patientRepository.GetByUserIdAsync(userId);
        return _mapper.Map<PatientProfileDto>(updated);
    }
}
