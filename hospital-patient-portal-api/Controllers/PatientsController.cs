using System.Security.Claims;
using HospitalPatientPortal.Api.DTOs.Common;
using HospitalPatientPortal.Api.DTOs.Patients;
using HospitalPatientPortal.Api.Helpers;
using HospitalPatientPortal.Api.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HospitalPatientPortal.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PatientsController : ControllerBase
{
    private readonly IPatientService _patientService;

    public PatientsController(IPatientService patientService)
    {
        _patientService = patientService;
    }

    [HttpGet]
    [Authorize(Roles = $"{Roles.Admin},{Roles.Doctor}")]
    public async Task<ActionResult<ApiResponseDto<IEnumerable<PatientSummaryDto>>>> GetAll()
    {
        var result = await _patientService.GetAllSummariesAsync();
        return Ok(ApiResponseDto<IEnumerable<PatientSummaryDto>>.Ok(result));
    }

    [HttpGet("{id:int}")]
    [Authorize(Roles = $"{Roles.Admin},{Roles.Doctor}")]
    public async Task<ActionResult<ApiResponseDto<PatientProfileDto>>> GetById(int id)
    {
        var result = await _patientService.GetByIdAsync(id);

        if (result is null)
            return NotFound(ApiResponseDto<PatientProfileDto>.Fail("Patient not found."));

        return Ok(ApiResponseDto<PatientProfileDto>.Ok(result));
    }

    [HttpGet("profile")]
    [Authorize(Roles = Roles.Patient)]
    public async Task<ActionResult<ApiResponseDto<PatientProfileDto>>> GetProfile()
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var result = await _patientService.GetProfileAsync(userId);

        if (result is null)
            return NotFound(ApiResponseDto<PatientProfileDto>.Fail("Profile not found."));

        return Ok(ApiResponseDto<PatientProfileDto>.Ok(result));
    }

    [HttpPut("profile")]
    [Authorize(Roles = Roles.Patient)]
    public async Task<ActionResult<ApiResponseDto<PatientProfileDto>>> UpdateProfile([FromBody] UpdatePatientProfileDto dto)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var result = await _patientService.UpdateProfileAsync(userId, dto);

        if (result is null)
            return NotFound(ApiResponseDto<PatientProfileDto>.Fail("Profile not found."));

        return Ok(ApiResponseDto<PatientProfileDto>.Ok(result, "Profile updated successfully."));
    }
}
