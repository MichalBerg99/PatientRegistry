using System.ComponentModel.DataAnnotations;
using PatientRegistry.Api.Domain;

namespace PatientRegistry.Api.Dtos;

public record LoginRequest(
    [Required] string Username,
    [Required, MaxLength(256)] string Password
);