using System.Security.Claims;
using HospitalPatientPortal.Api.DTOs.Common;
using HospitalPatientPortal.Api.DTOs.Stats;
using HospitalPatientPortal.Api.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HospitalPatientPortal.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class StatsController : ControllerBase
{
    private readonly IStatsService _statsService;

    public StatsController(IStatsService statsService)
    {
        _statsService = statsService;
    }

    [HttpGet("dashboard")]
    public async Task<ActionResult<ApiResponseDto<DashboardStatsDto>>> GetDashboardStats()
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var role = User.FindFirstValue(ClaimTypes.Role)!;
        var result = await _statsService.GetDashboardStatsAsync(userId, role);
        return Ok(ApiResponseDto<DashboardStatsDto>.Ok(result));
    }
}
