using HospitalPatientPortal.Api.DTOs.Appointments;

namespace HospitalPatientPortal.Api.Interfaces;

public interface IAppointmentService
{
    Task<IEnumerable<AppointmentDto>> GetAllAsync(int userId, string role);
    Task<AppointmentDto?> GetByIdAsync(int id, int userId, string role);
    Task<AppointmentDto> CreateAsync(CreateAppointmentDto dto, int userId);
    Task<AppointmentDto?> UpdateAsync(int id, UpdateAppointmentDto dto, int userId, string role);
    Task<bool> DeleteAsync(int id, int userId, string role);
    Task<IEnumerable<AppointmentHistoryDto>> GetHistoryAsync(int appointmentId, int userId, string role);
}
