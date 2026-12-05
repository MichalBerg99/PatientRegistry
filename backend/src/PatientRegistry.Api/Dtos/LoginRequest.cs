using System.ComponentModel.DataAnnotations;
using PatientRegistry.Api.Domain;

namespace PatientRegistry.Api.Dtos;

public record LoginRequest(
    [property: Required] string Username,
    [property: Required, MaxLength(256)] string Password
);