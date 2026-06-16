using System.Security.Claims;
using HospitalPatientPortal.Api.DTOs.Common;
using HospitalPatientPortal.Api.DTOs.MedicalRecords;
using HospitalPatientPortal.Api.Helpers;
using HospitalPatientPortal.Api.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HospitalPatientPortal.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class MedicalRecordsController : ControllerBase
{
    private readonly IMedicalRecordService _medicalRecordService;

    public MedicalRecordsController(IMedicalRecordService medicalRecordService)
    {
        _medicalRecordService = medicalRecordService;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponseDto<IEnumerable<MedicalRecordResponseDto>>>> GetAll()
    {
        var (userId, role) = GetCurrentUser();
        var result = await _medicalRecordService.GetAllAsync(userId, role);
        return Ok(ApiResponseDto<IEnumerable<MedicalRecordResponseDto>>.Ok(result));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApiResponseDto<MedicalRecordResponseDto>>> GetById(int id)
    {
        var (userId, role) = GetCurrentUser();
        var result = await _medicalRecordService.GetByIdAsync(id, userId, role);

        if (result is null)
            return NotFound(ApiResponseDto<MedicalRecordResponseDto>.Fail("Medical record not found."));

        return Ok(ApiResponseDto<MedicalRecordResponseDto>.Ok(result));
    }

    [HttpGet("patient/{patientId:int}")]
    public async Task<ActionResult<ApiResponseDto<IEnumerable<MedicalRecordResponseDto>>>> GetByPatientId(int patientId)
    {
        var (userId, role) = GetCurrentUser();
        var result = await _medicalRecordService.GetByPatientIdAsync(patientId, userId, role);
        return Ok(ApiResponseDto<IEnumerable<MedicalRecordResponseDto>>.Ok(result));
    }

    [HttpPost]
    [Authorize(Roles = $"{Roles.Admin},{Roles.Doctor}")]
    public async Task<ActionResult<ApiResponseDto<MedicalRecordResponseDto>>> Create(
        [FromBody] MedicalRecordCreateDto dto)
    {
        var (userId, role) = GetCurrentUser();
        var result = await _medicalRecordService.CreateAsync(dto, userId, role);
        return CreatedAtAction(nameof(GetById), new { id = result.Id },
            ApiResponseDto<MedicalRecordResponseDto>.Ok(result, "Medical record created successfully."));
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = $"{Roles.Admin},{Roles.Doctor}")]
    public async Task<ActionResult<ApiResponseDto<MedicalRecordResponseDto>>> Update(
        int id, [FromBody] MedicalRecordUpdateDto dto)
    {
        var (userId, role) = GetCurrentUser();
        var result = await _medicalRecordService.UpdateAsync(id, dto, userId, role);

        if (result is null)
            return NotFound(ApiResponseDto<MedicalRecordResponseDto>.Fail("Medical record not found."));

        return Ok(ApiResponseDto<MedicalRecordResponseDto>.Ok(result, "Medical record updated successfully."));
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<ApiResponseDto<object>>> Delete(int id)
    {
        var (userId, role) = GetCurrentUser();
        var deleted = await _medicalRecordService.DeleteAsync(id, userId, role);

        if (!deleted)
            return NotFound(ApiResponseDto<object>.Fail("Medical record not found."));

        return Ok(ApiResponseDto<object>.Ok(new { }, "Medical record deleted successfully."));
    }

    private (int UserId, string Role) GetCurrentUser()
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var role = User.FindFirstValue(ClaimTypes.Role)!;
        return (userId, role);
    }
}
