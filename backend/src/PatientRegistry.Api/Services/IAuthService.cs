using PatientRegistry.Api.Dtos;

namespace PatientRegistry.Api.Services;

public interface IAuthService
{
    Task<LoginResponse?> LoginAsync(LoginRequest request);
}