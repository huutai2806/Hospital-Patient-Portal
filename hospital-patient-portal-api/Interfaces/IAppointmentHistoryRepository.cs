using HospitalPatientPortal.Api.Entities;

namespace HospitalPatientPortal.Api.Interfaces;

public interface IAppointmentHistoryRepository
{
    Task AddAsync(AppointmentHistory history);
    Task<IEnumerable<AppointmentHistory>> GetByAppointmentIdAsync(int appointmentId);
    Task<IEnumerable<AppointmentHistory>> GetRecentAsync(int take);
}
