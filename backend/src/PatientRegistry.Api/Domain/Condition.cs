namespace PatientRegistry.Api.Domain;

public class Condition
{
    public Guid Id { get; private set; }
    public Guid PatientId { get; private set; }
    public string Name { get; private set; } = string.Empty;

    private Condition()
    {
    }

    public Condition(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Condition name cannot be null or empty.", nameof(name));
        }

        Id = Guid.NewGuid();
        Name = name.Trim();
    }
}