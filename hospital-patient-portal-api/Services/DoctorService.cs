using AutoMapper;
using HospitalPatientPortal.Api.DTOs.Doctors;
using HospitalPatientPortal.Api.Entities;
using HospitalPatientPortal.Api.Interfaces;

namespace HospitalPatientPortal.Api.Services;

public class DoctorService : IDoctorService
{
    private readonly IDoctorRepository _doctorRepository;
    private readonly IMapper _mapper;

    public DoctorService(IDoctorRepository doctorRepository, IMapper mapper)
    {
        _doctorRepository = doctorRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<DoctorDto>> GetAllAsync(bool activeOnly)
    {
        var doctors = await _doctorRepository.GetAllAsync(activeOnly);
        return _mapper.Map<IEnumerable<DoctorDto>>(doctors);
    }

    public async Task<DoctorDto?> GetByIdAsync(int id)
    {
        var doctor = await _doctorRepository.GetByIdAsync(id);
        return doctor is null ? null : _mapper.Map<DoctorDto>(doctor);
    }

    public async Task<DoctorDto> CreateAsync(CreateDoctorDto dto)
    {
        var doctor = new Doctor
        {
            FullName = dto.FullName.Trim(),
            Specialty = dto.Specialty.Trim(),
            Phone = dto.Phone?.Trim(),
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        await _doctorRepository.AddAsync(doctor);
        return _mapper.Map<DoctorDto>(doctor);
    }

    public async Task<DoctorDto?> UpdateAsync(int id, UpdateDoctorDto dto)
    {
        var doctor = await _doctorRepository.GetByIdAsync(id);
        if (doctor is null) return null;

        doctor.FullName = dto.FullName.Trim();
        doctor.Specialty = dto.Specialty.Trim();
        doctor.Phone = dto.Phone?.Trim();
        doctor.IsActive = dto.IsActive;

        await _doctorRepository.UpdateAsync(doctor);
        return _mapper.Map<DoctorDto>(doctor);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var doctor = await _doctorRepository.GetByIdAsync(id);
        if (doctor is null) return false;

        if (await _doctorRepository.HasAppointmentsAsync(id))
        {
            doctor.IsActive = false;
            await _doctorRepository.UpdateAsync(doctor);
            return true;
        }

        doctor.IsActive = false;
        await _doctorRepository.UpdateAsync(doctor);
        return true;
    }
}
