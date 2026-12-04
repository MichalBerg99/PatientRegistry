namespace PatientRegistry.Api.Dtos;

public record PatientResponse(
    Guid Id,
    string Name,
    DateTime DateOfBirth,
    int Age,
    IReadOnlyList<ConditionResponse> Conditions);