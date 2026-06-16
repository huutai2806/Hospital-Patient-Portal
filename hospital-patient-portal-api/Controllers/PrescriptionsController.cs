using System.Security.Claims;
using HospitalPatientPortal.Api.DTOs.Common;
using HospitalPatientPortal.Api.DTOs.Prescriptions;
using HospitalPatientPortal.Api.Helpers;
using HospitalPatientPortal.Api.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HospitalPatientPortal.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PrescriptionsController : ControllerBase
{
    private readonly IPrescriptionService _prescriptionService;

    public PrescriptionsController(IPrescriptionService prescriptionService)
    {
        _prescriptionService = prescriptionService;
    }

    [HttpGet("medicalrecord/{medicalRecordId:int}")]
    public async Task<ActionResult<ApiResponseDto<IEnumerable<PrescriptionResponseDto>>>> GetByMedicalRecordId(
        int medicalRecordId)
    {
        var (userId, role) = GetCurrentUser();
        var result = await _prescriptionService.GetByMedicalRecordIdAsync(medicalRecordId, userId, role);
        return Ok(ApiResponseDto<IEnumerable<PrescriptionResponseDto>>.Ok(result));
    }

    [HttpPost]
    [Authorize(Roles = $"{Roles.Admin},{Roles.Doctor}")]
    public async Task<ActionResult<ApiResponseDto<PrescriptionResponseDto>>> Create(
        [FromBody] PrescriptionCreateDto dto)
    {
        var (userId, role) = GetCurrentUser();
        var result = await _prescriptionService.CreateAsync(dto, userId, role);
        return Ok(ApiResponseDto<PrescriptionResponseDto>.Ok(result, "Prescription created successfully."));
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = $"{Roles.Admin},{Roles.Doctor}")]
    public async Task<ActionResult<ApiResponseDto<PrescriptionResponseDto>>> Update(
        int id, [FromBody] PrescriptionUpdateDto dto)
    {
        var (userId, role) = GetCurrentUser();
        var result = await _prescriptionService.UpdateAsync(id, dto, userId, role);

        if (result is null)
            return NotFound(ApiResponseDto<PrescriptionResponseDto>.Fail("Prescription not found."));

        return Ok(ApiResponseDto<PrescriptionResponseDto>.Ok(result, "Prescription updated successfully."));
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<ApiResponseDto<object>>> Delete(int id)
    {
        var (userId, role) = GetCurrentUser();
        var deleted = await _prescriptionService.DeleteAsync(id, userId, role);

        if (!deleted)
            return NotFound(ApiResponseDto<object>.Fail("Prescription not found."));

        return Ok(ApiResponseDto<object>.Ok(new { }, "Prescription deleted successfully."));
    }

    private (int UserId, string Role) GetCurrentUser()
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var role = User.FindFirstValue(ClaimTypes.Role)!;
        return (userId, role);
    }
}
