using HospitalPatientPortal.Api.Entities;

namespace HospitalPatientPortal.Api.Interfaces;

public interface IDoctorRepository
{
    Task<IEnumerable<Doctor>> GetAllAsync(bool activeOnly);
    Task<Doctor?> GetByIdAsync(int id);
    Task<Doctor?> GetByUserIdAsync(int userId);
    Task<Doctor> AddAsync(Doctor doctor);
    Task UpdateAsync(Doctor doctor);
    Task<bool> HasAppointmentsAsync(int doctorId);
}
