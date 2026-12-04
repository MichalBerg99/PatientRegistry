using System.ComponentModel.DataAnnotations;

namespace PatientRegistry.Api.Dtos;

public record CreateConditionRequest(
    [Required, MaxLength(100)] string Name);