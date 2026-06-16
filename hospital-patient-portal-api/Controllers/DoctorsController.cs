using HospitalPatientPortal.Api.DTOs.Common;
using HospitalPatientPortal.Api.DTOs.Doctors;
using HospitalPatientPortal.Api.Helpers;
using HospitalPatientPortal.Api.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HospitalPatientPortal.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DoctorsController : ControllerBase
{
    private readonly IDoctorService _doctorService;

    public DoctorsController(IDoctorService doctorService)
    {
        _doctorService = doctorService;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponseDto<IEnumerable<DoctorDto>>>> GetAll([FromQuery] bool activeOnly = true)
    {
        var result = await _doctorService.GetAllAsync(activeOnly);
        return Ok(ApiResponseDto<IEnumerable<DoctorDto>>.Ok(result));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApiResponseDto<DoctorDto>>> GetById(int id)
    {
        var result = await _doctorService.GetByIdAsync(id);
        if (result is null)
            return NotFound(ApiResponseDto<DoctorDto>.Fail("Doctor not found."));

        return Ok(ApiResponseDto<DoctorDto>.Ok(result));
    }

    [HttpPost]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<ApiResponseDto<DoctorDto>>> Create([FromBody] CreateDoctorDto dto)
    {
        var result = await _doctorService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = result.Id },
            ApiResponseDto<DoctorDto>.Ok(result, "Doctor created successfully."));
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<ApiResponseDto<DoctorDto>>> Update(int id, [FromBody] UpdateDoctorDto dto)
    {
        var result = await _doctorService.UpdateAsync(id, dto);
        if (result is null)
            return NotFound(ApiResponseDto<DoctorDto>.Fail("Doctor not found."));

        return Ok(ApiResponseDto<DoctorDto>.Ok(result, "Doctor updated successfully."));
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<ApiResponseDto<object>>> Delete(int id)
    {
        var deleted = await _doctorService.DeleteAsync(id);
        if (!deleted)
            return NotFound(ApiResponseDto<object>.Fail("Doctor not found."));

        return Ok(ApiResponseDto<object>.Ok(new { }, "Doctor deactivated successfully."));
    }
}
