using System.ComponentModel.DataAnnotations;

namespace PatientRegistry.Api.Dtos;

public record AddConditionRequest(
    [property: Required, MaxLength(100)] string Name);