using HospitalPatientPortal.Api.Data;
using HospitalPatientPortal.Api.DTOs.Auth;
using HospitalPatientPortal.Api.Entities;
using HospitalPatientPortal.Api.Helpers;
using HospitalPatientPortal.Api.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HospitalPatientPortal.Api.Services;

public class AuthService : IAuthService
{
    private readonly AppDbContext _context;
    private readonly IUserRepository _userRepository;
    private readonly IPatientRepository _patientRepository;
    private readonly ITokenService _tokenService;

    public AuthService(
        AppDbContext context,
        IUserRepository userRepository,
        IPatientRepository patientRepository,
        ITokenService tokenService)
    {
        _context = context;
        _userRepository = userRepository;
        _patientRepository = patientRepository;
        _tokenService = tokenService;
    }

    public async Task<AuthResponseDto> RegisterAsync(RegisterRequestDto request)
    {
        if (await _userRepository.EmailExistsAsync(request.Email))
            throw new InvalidOperationException("Email is already registered.");

        var user = new User
        {
            FullName = request.FullName,
            Email = request.Email.ToLowerInvariant(),
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            Role = Roles.Patient,
            CreatedAt = DateTime.UtcNow,
            LastLoginAt = DateTime.UtcNow
        };

        var patient = new Patient
        {
            DateOfBirth = request.DateOfBirth,
            Gender = request.Gender,
            Phone = request.Phone,
            Address = request.Address
        };

        await using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            await _userRepository.AddAsync(user);

            patient.UserId = user.Id;
            await _patientRepository.AddAsync(patient);

            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }

        return BuildAuthResponse(user);
    }

    public async Task<AuthResponseDto> LoginAsync(LoginRequestDto request)
    {
        var user = await _userRepository.GetByEmailAsync(request.Email.ToLowerInvariant());

        if (user is null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            throw new UnauthorizedAccessException("Invalid username or password");

        user.LastLoginAt = DateTime.UtcNow;
        await _userRepository.UpdateAsync(user);

        return BuildAuthResponse(user);
    }

    private AuthResponseDto BuildAuthResponse(User user) => new()
    {
        Token = _tokenService.GenerateToken(user),
        FullName = user.FullName,
        Email = user.Email,
        Role = user.Role
    };
}
