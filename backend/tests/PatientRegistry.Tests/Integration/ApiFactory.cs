using System.Net.Http.Headers;
using Microsoft.AspNetCore.Hosting;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using PatientRegistry.Api.Dtos;
using Testcontainers.PostgreSql;

namespace PatientRegistry.Tests.Integration;

public class ApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly PostgreSqlContainer _db = new PostgreSqlBuilder("postgres:17").Build();

    public async Task InitializeAsync() => await _db.StartAsync();

    async Task IAsyncLifetime.DisposeAsync()
    {
        await _db.DisposeAsync();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting("ConnectionStrings:PatientRegistryDb", _db.GetConnectionString());
        builder.UseSetting("Seed:Users:0:Username", AdminUser);
        builder.UseSetting("Seed:Users:0:Password", Password);
        builder.UseSetting("Seed:Users:0:Role", "Admin");
        builder.UseSetting("Seed:Users:1:Username", RegularUser);
        builder.UseSetting("Seed:Users:1:Password", Password);
        builder.UseSetting("Seed:Users:1:Role", "User");
    }

    public const string AdminUser = "testadmin";
    public const string RegularUser = "testuser";
    public const string Password = "Test123!";

    public Task<HttpClient> CreateAuthenticatedClientAsync() => CreateAuthenticatedClientAsync(RegularUser);

    public Task<HttpClient> CreateAdminClientAsync() => CreateAuthenticatedClientAsync(AdminUser);

    private async Task<HttpClient> CreateAuthenticatedClientAsync(string username)
    {
        var client = CreateClient();
        var response = await client.PostAsJsonAsync("/api/auth/login", new LoginRequest(username, Password));
        response.EnsureSuccessStatusCode();
        var login = await response.Content.ReadFromJsonAsync<LoginResponse>();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", login!.AccessToken);
        return client;
    }
}

[CollectionDefinition("api")]
public class ApiCollection : ICollectionFixture<ApiFactory>;
