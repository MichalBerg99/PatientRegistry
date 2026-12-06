using PatientRegistry.Api.Domain;

namespace PatientRegistry.Api.Dtos;

public static class PatientMappings
{
    public static PatientResponse ToPatientResponse(this Patient patient)
        => new(
            patient.Id,
            patient.Name,
            patient.DateOfBirth,
            patient.GetAge(),
            patient.Conditions.Select(c => c.ToConditionResponse()).ToList());

    public static ConditionResponse ToConditionResponse(this Condition condition)
        => new(
            condition.Id,
            condition.Name);
}