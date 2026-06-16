using System.Security.Claims;
using HospitalPatientPortal.Api.DTOs.Common;
using HospitalPatientPortal.Api.DTOs.LabResults;
using HospitalPatientPortal.Api.Helpers;
using HospitalPatientPortal.Api.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HospitalPatientPortal.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class LabResultsController : ControllerBase
{
    private readonly ILabResultService _labResultService;

    public LabResultsController(ILabResultService labResultService)
    {
        _labResultService = labResultService;
    }

    [HttpGet("medicalrecord/{medicalRecordId:int}")]
    public async Task<ActionResult<ApiResponseDto<IEnumerable<LabResultResponseDto>>>> GetByMedicalRecordId(
        int medicalRecordId)
    {
        var (userId, role) = GetCurrentUser();
        var result = await _labResultService.GetByMedicalRecordIdAsync(medicalRecordId, userId, role);
        return Ok(ApiResponseDto<IEnumerable<LabResultResponseDto>>.Ok(result));
    }

    [HttpPost]
    [Authorize(Roles = $"{Roles.Admin},{Roles.Doctor}")]
    public async Task<ActionResult<ApiResponseDto<LabResultResponseDto>>> Create(
        [FromBody] LabResultCreateDto dto)
    {
        var (userId, role) = GetCurrentUser();
        var result = await _labResultService.CreateAsync(dto, userId, role);
        return Ok(ApiResponseDto<LabResultResponseDto>.Ok(result, "Lab result created successfully."));
    }

    [HttpPost("{id:int}/upload")]
    [Authorize(Roles = $"{Roles.Admin},{Roles.Doctor}")]
    public async Task<ActionResult<ApiResponseDto<LabResultResponseDto>>> UploadReport(
        int id, IFormFile file)
    {
        var (userId, role) = GetCurrentUser();
        var result = await _labResultService.UploadReportAsync(id, file, userId, role);

        if (result is null)
            return NotFound(ApiResponseDto<LabResultResponseDto>.Fail("Lab result not found."));

        return Ok(ApiResponseDto<LabResultResponseDto>.Ok(result, "Report uploaded successfully."));
    }

    [HttpGet("{id:int}/download")]
    public async Task<IActionResult> DownloadReport(int id)
    {
        var (userId, role) = GetCurrentUser();
        var result = await _labResultService.DownloadReportAsync(id, userId, role);

        if (result is null)
            return NotFound(ApiResponseDto<object>.Fail("Report not found."));

        return File(result.Value.Content, result.Value.ContentType, result.Value.FileName);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<ApiResponseDto<object>>> Delete(int id)
    {
        var (userId, role) = GetCurrentUser();
        var deleted = await _labResultService.DeleteAsync(id, userId, role);

        if (!deleted)
            return NotFound(ApiResponseDto<object>.Fail("Lab result not found."));

        return Ok(ApiResponseDto<object>.Ok(new { }, "Lab result deleted successfully."));
    }

    private (int UserId, string Role) GetCurrentUser()
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var role = User.FindFirstValue(ClaimTypes.Role)!;
        return (userId, role);
    }
}
