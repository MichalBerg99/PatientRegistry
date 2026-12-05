using System.ComponentModel.DataAnnotations;

namespace PatientRegistry.Api.Dtos;

public record AddConditionRequest(
    [Required, MaxLength(100)] string Name);