namespace PatientRegistry.Api.Domain;

public class Patient
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
    public List<Condition> Conditions { get; set; } = [];
}