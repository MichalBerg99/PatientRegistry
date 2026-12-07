using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using PatientRegistry.Api.Auth;
using PatientRegistry.Api.Data;
using PatientRegistry.Api.Domain;
using PatientRegistry.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddDbContext<PatientRegistryDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("PatientRegistryDb")));

builder.Services.AddScoped<IPatientService, PatientService>();

builder.Services.AddOptions<JwtOptions>()
    .Bind(builder.Configuration.GetSection("Jwt"))
    .Validate(o => o.Key.Length >= 32, "Jwt:Key must be atleast 32 chars")
    .ValidateOnStart();

builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton<ITokenService, TokenService>();
builder.Services.AddSingleton<IPasswordHasher<User>, PasswordHasher<User>>();
builder.Services.AddScoped<IAuthService, AuthService>();

const string angularClientPolicy = "AngularClient";
var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
builder.Services.AddCors(options =>
{
    options.AddPolicy(angularClientPolicy, policy =>
    {
        policy.WithOrigins(allowedOrigins)
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var jwt = builder.Configuration.GetSection("Jwt").Get<JwtOptions>()
          ?? throw new InvalidOperationException("Jwt config missing");

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(o =>
    {
        o.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwt.Issuer,
            ValidateAudience = true,
            ValidAudience = jwt.Audience,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key))
        };
    });

builder.Services.AddAuthorization();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<PatientRegistryDbContext>();
    await db.Database.MigrateAsync();

    var seedUsers = builder.Configuration.GetSection("Seed:Users").Get<List<SeedUser>>() ?? [];
    var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<User>>();

    foreach (var s in seedUsers)
    {
        if (string.IsNullOrWhiteSpace(s.Username) || string.IsNullOrWhiteSpace(s.Password)) continue;
        if (await db.Users.AnyAsync(u => u.Username == s.Username)) continue;

        db.Users.Add(new User(s.Username, hasher.HashPassword(null!, s.Password), s.Role));
    }

    await db.SaveChangesAsync();

    if (builder.Configuration.GetValue<bool>("Seed:DemoData"))
    {
        await DemoDataSeeder.SeedAsync(db);
    }
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseCors(angularClientPolicy);
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.Run();

public partial class Program;