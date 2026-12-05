using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PatientRegistry.Api.Data;
using PatientRegistry.Api.Domain;
using PatientRegistry.Api.Dtos;

namespace PatientRegistry.Api.Services;

public class AuthService(
    PatientRegistryDbContext context,
    IPasswordHasher<User> passwordHasher,
    ITokenService tokenService) : IAuthService
{
    public async Task<LoginResponse?> LoginAsync(LoginRequest request)
    {
        var userName = request.Username.Trim();
        var user = await context.Users.AsNoTracking().FirstOrDefaultAsync(u => u.UserName == userName);

        if (user is null)
        {
            return null;
        }

        var result = passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
        if (result == PasswordVerificationResult.Failed)
        {
            return null;
        }

        return tokenService.CreateAccessToken(user);
    }
}