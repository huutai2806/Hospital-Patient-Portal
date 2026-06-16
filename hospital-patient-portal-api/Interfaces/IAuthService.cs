using HospitalPatientPortal.Api.DTOs.Auth;

namespace HospitalPatientPortal.Api.Interfaces;

public interface IAuthService
{
    Task<AuthResponseDto> RegisterAsync(RegisterRequestDto request);
    Task<AuthResponseDto> LoginAsync(LoginRequestDto request);
}
