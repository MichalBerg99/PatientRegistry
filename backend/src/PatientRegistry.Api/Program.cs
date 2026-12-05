using Microsoft.EntityFrameworkCore;
using PatientRegistry.Api.Data;
using PatientRegistry.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddScoped<IPatientService, PatientService>();
builder.Services.AddDbContext<PatientRegistryDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("PatientRegistryDb")));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<PatientRegistryDbContext>();
    await db.Database.MigrateAsync();
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();