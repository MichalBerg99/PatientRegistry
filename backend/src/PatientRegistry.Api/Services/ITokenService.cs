using PatientRegistry.Api.Domain;
using PatientRegistry.Api.Dtos;

namespace PatientRegistry.Api.Services;

public interface ITokenService
{
    LoginResponse CreateAccessToken(User user);
}