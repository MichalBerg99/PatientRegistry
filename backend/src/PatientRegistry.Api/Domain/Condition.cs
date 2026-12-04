namespace PatientRegistry.Api.Domain;

public class Condition
{
    public Guid Id { get; set; }
    public Guid PatientId { get; set; }
    public string Name { get; set; } = string.Empty;
}