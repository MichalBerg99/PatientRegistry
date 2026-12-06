using System.Net;
using System.Net.Http.Json;
using PatientRegistry.Api.Dtos;

namespace PatientRegistry.Tests.Integration;

[Collection("api")]
public class AuthApiTests(ApiFactory factory)
{
    [Fact]
    public async Task Login_ValidCredentials_ReturnsToken()
    {
        var response = await factory.CreateClient()
            .PostAsJsonAsync("/api/auth/login", new LoginRequest("testuser", "Test123!"));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var login = await response.Content.ReadFromJsonAsync<LoginResponse>();
        Assert.False(string.IsNullOrWhiteSpace(login!.AccessToken));
    }

    [Theory]
    [InlineData("testuser", "feil-passord")]
    [InlineData("ukjent", "Test123!")]
    public async Task Login_InvalidCredentials_Returns401(string username, string password)
    {
        var response = await factory.CreateClient()
            .PostAsJsonAsync("/api/auth/login", new LoginRequest(username, password));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Patients_WithoutToken_Returns401()
    {
        var response = await factory.CreateClient().GetAsync("/api/patients");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Patients_WithInvalidToken_Returns401()
    {
        var client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new("Bearer", "ikke.en.token");

        var response = await client.GetAsync("/api/patients");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}
