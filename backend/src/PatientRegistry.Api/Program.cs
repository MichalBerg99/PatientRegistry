using Microsoft.EntityFrameworkCore;
using PatientRegistry.Api.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddDbContext<PatientRegistryDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("PatientRegistryDb")));


var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();