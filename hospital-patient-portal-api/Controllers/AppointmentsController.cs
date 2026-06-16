using System.Security.Claims;
using HospitalPatientPortal.Api.DTOs.Appointments;
using HospitalPatientPortal.Api.DTOs.Common;
using HospitalPatientPortal.Api.Helpers;
using HospitalPatientPortal.Api.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HospitalPatientPortal.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AppointmentsController : ControllerBase
{
    private readonly IAppointmentService _appointmentService;

    public AppointmentsController(IAppointmentService appointmentService)
    {
        _appointmentService = appointmentService;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponseDto<IEnumerable<AppointmentDto>>>> GetAll()
    {
        var (userId, role) = GetCurrentUser();
        var result = await _appointmentService.GetAllAsync(userId, role);
        return Ok(ApiResponseDto<IEnumerable<AppointmentDto>>.Ok(result));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApiResponseDto<AppointmentDto>>> GetById(int id)
    {
        var (userId, role) = GetCurrentUser();
        var result = await _appointmentService.GetByIdAsync(id, userId, role);

        if (result is null)
            return NotFound(ApiResponseDto<AppointmentDto>.Fail("Appointment not found."));

        return Ok(ApiResponseDto<AppointmentDto>.Ok(result));
    }

    [HttpPost]
    [Authorize(Roles = Roles.Patient)]
    public async Task<ActionResult<ApiResponseDto<AppointmentDto>>> Create([FromBody] CreateAppointmentDto dto)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var result = await _appointmentService.CreateAsync(dto, userId);
        return CreatedAtAction(nameof(GetById), new { id = result.Id },
            ApiResponseDto<AppointmentDto>.Ok(result, "Appointment created successfully."));
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ApiResponseDto<AppointmentDto>>> Update(int id, [FromBody] UpdateAppointmentDto dto)
    {
        var (userId, role) = GetCurrentUser();
        var result = await _appointmentService.UpdateAsync(id, dto, userId, role);

        if (result is null)
            return NotFound(ApiResponseDto<AppointmentDto>.Fail("Appointment not found."));

        return Ok(ApiResponseDto<AppointmentDto>.Ok(result, "Appointment updated successfully."));
    }

    [HttpGet("{id:int}/history")]
    public async Task<ActionResult<ApiResponseDto<IEnumerable<AppointmentHistoryDto>>>> GetHistory(int id)
    {
        var (userId, role) = GetCurrentUser();
        var result = await _appointmentService.GetHistoryAsync(id, userId, role);
        return Ok(ApiResponseDto<IEnumerable<AppointmentHistoryDto>>.Ok(result));
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult<ApiResponseDto<object>>> Delete(int id)
    {
        var (userId, role) = GetCurrentUser();
        var deleted = await _appointmentService.DeleteAsync(id, userId, role);

        if (!deleted)
            return NotFound(ApiResponseDto<object>.Fail("Appointment not found."));

        return Ok(ApiResponseDto<object>.Ok(new { }, "Appointment deleted successfully."));
    }

    private (int UserId, string Role) GetCurrentUser()
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var role = User.FindFirstValue(ClaimTypes.Role)!;
        return (userId, role);
    }
}
