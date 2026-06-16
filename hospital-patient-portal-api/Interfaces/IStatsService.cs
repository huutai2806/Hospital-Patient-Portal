using HospitalPatientPortal.Api.DTOs.Stats;

namespace HospitalPatientPortal.Api.Interfaces;

public interface IStatsService
{
    Task<DashboardStatsDto> GetDashboardStatsAsync(int userId, string role);
}
