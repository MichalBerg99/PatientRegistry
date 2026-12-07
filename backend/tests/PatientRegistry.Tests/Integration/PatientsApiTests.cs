using System.Net;
using System.Net.Http.Json;
using PatientRegistry.Api.Dtos;

namespace PatientRegistry.Tests.Integration;

[Collection("api")]
public class PatientsApiTests(ApiFactory factory)
{
    private static readonly DateTime Birth = new(1990, 1, 1);

    private async Task<PatientResponse> CreateAsync(HttpClient client, string name)
    {
        var response = await client.PostAsJsonAsync("/api/patients", new CreatePatientRequest(name, Birth));
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<PatientResponse>())!;
    }

    [Fact]
    public async Task Create_ValidPatient_Returns201AndCanBeFetched()
    {
        var client = await factory.CreateAuthenticatedClientAsync();

        var created = await CreateAsync(client, "Kari Nordmann");
        var fetched = await client.GetAsync($"/api/patients/{created.Id}");

        Assert.Equal(HttpStatusCode.OK, fetched.StatusCode);
    }

    [Fact]
    public async Task Create_FutureDateOfBirth_Returns400()
    {
        var client = await factory.CreateAuthenticatedClientAsync();

        var response = await client.PostAsJsonAsync("/api/patients",
            new CreatePatientRequest("Fremtid", DateTime.UtcNow.AddYears(1)));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Create_MissingName_Returns400()
    {
        var client = await factory.CreateAuthenticatedClientAsync();

        var response = await client.PostAsJsonAsync("/api/patients", new { dateOfBirth = Birth });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task GetById_Unknown_Returns404()
    {
        var client = await factory.CreateAuthenticatedClientAsync();

        var response = await client.GetAsync($"/api/patients/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task GetAll_SearchByName_ReturnsOnlyMatches()
    {
        var client = await factory.CreateAuthenticatedClientAsync();
        var unique = $"Sok{Guid.NewGuid():N}";
        await CreateAsync(client, $"{unique} Hansen");
        await CreateAsync(client, "Helt Annen");

        var result = await client.GetFromJsonAsync<List<PatientResponse>>($"/api/patients?search={unique.ToLower()}");

        Assert.Single(result!);
    }

    [Fact]
    public async Task AddCondition_Duplicate_Returns409()
    {
        var client = await factory.CreateAuthenticatedClientAsync();
        var patient = await CreateAsync(client, "Kondisjon Test");
        var url = $"/api/patients/{patient.Id}/conditions";

        var first = await client.PostAsJsonAsync(url, new AddConditionRequest("Astma"));
        var second = await client.PostAsJsonAsync(url, new AddConditionRequest("astma"));

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, second.StatusCode);
    }

    [Fact]
    public async Task AddCondition_UnknownPatient_Returns404()
    {
        var client = await factory.CreateAuthenticatedClientAsync();

        var response = await client.PostAsJsonAsync($"/api/patients/{Guid.NewGuid()}/conditions",
            new AddConditionRequest("Astma"));

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task RemoveCondition_Existing_Returns204()
    {
        var client = await factory.CreateAuthenticatedClientAsync();
        var patient = await CreateAsync(client, "Fjern Kondisjon");
        var added = await client.PostAsJsonAsync($"/api/patients/{patient.Id}/conditions",
            new AddConditionRequest("Diabetes"));
        var condition = (await added.Content.ReadFromJsonAsync<PatientResponse>())!.Conditions.Single();

        var response = await client.DeleteAsync($"/api/patients/{patient.Id}/conditions/{condition.Id}");

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }

    [Fact]
    public async Task Delete_AsAdmin_Returns204ThenNotFound()
    {
        var client = await factory.CreateAdminClientAsync();
        var patient = await CreateAsync(client, "Slett Meg");

        var first = await client.DeleteAsync($"/api/patients/{patient.Id}");
        var second = await client.DeleteAsync($"/api/patients/{patient.Id}");

        Assert.Equal(HttpStatusCode.NoContent, first.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, second.StatusCode);
    }

    [Fact]
    public async Task Delete_AsUser_Returns403AndPatientIsKept()
    {
        var user = await factory.CreateAuthenticatedClientAsync();
        var patient = await CreateAsync(user, "Skal Ikke Slettes");

        var response = await user.DeleteAsync($"/api/patients/{patient.Id}");
        var fetched = await user.GetAsync($"/api/patients/{patient.Id}");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        Assert.Equal(HttpStatusCode.OK, fetched.StatusCode);
    }

    [Fact]
    public async Task Delete_Anonymous_Returns401()
    {
        var response = await factory.CreateClient().DeleteAsync($"/api/patients/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}
