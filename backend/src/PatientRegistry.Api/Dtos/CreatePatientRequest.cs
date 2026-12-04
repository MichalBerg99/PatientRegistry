using System.ComponentModel.DataAnnotations;

namespace PatientRegistry.Api.Dtos;

public record CreatePatientRequest(
    [Required, MaxLength(100)] string Name,
    [Required] DateTime? DateOfBirth
);