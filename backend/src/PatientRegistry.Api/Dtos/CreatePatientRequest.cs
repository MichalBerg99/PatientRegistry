using System.ComponentModel.DataAnnotations;

namespace PatientRegistry.Api.Dtos;

public record CreatePatientRequest(
    [property: Required, MaxLength(100)] string Name,
    [property: Required] DateTime? DateOfBirth
);