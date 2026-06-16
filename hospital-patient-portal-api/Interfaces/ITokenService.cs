using HospitalPatientPortal.Api.Entities;

namespace HospitalPatientPortal.Api.Interfaces;

public interface ITokenService
{
    string GenerateToken(User user);
}
