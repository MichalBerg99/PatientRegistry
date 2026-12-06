namespace PatientRegistry.Api.Domain;

public class Patient
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public DateTime DateOfBirth { get; private set; }
    public List<Condition> Conditions { get; private set; } = [];

    private Patient()
    {
    }

    public Patient(string name, DateTime dateOfBirth)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Name cannot be null or empty.", nameof(name));
        }

        if (dateOfBirth.Date > DateTime.UtcNow.Date)
        {
            throw new ArgumentException("Date of birth cannot be in the future.", nameof(dateOfBirth));
        }

        Id = Guid.NewGuid();
        Name = name.Trim();
        DateOfBirth = dateOfBirth;
    }

    public Condition AddCondition(string conditionName)
    {
        if (string.IsNullOrWhiteSpace(conditionName))
        {
            throw new ArgumentException("Condition name cannot be null or empty.", nameof(conditionName));
        }

        conditionName = conditionName.Trim();
        if (Conditions.Any(c =>
                string.Equals(c.Name, conditionName, StringComparison.OrdinalIgnoreCase)))
        {
            throw new InvalidOperationException(
                $"Condition '{conditionName}' already exists for this patient.");
        }

        var condition = new Condition(conditionName);
        Conditions.Add(condition);
        return condition;
    }

    public bool RemoveCondition(Guid conditionId)
    {
        var condition = Conditions.FirstOrDefault(c => c.Id == conditionId);
        return condition is not null && Conditions.Remove(condition);
    }

    public int GetAge() => GetAge(DateTime.UtcNow.Date);

    public int GetAge(DateTime today)
    {
        today = today.Date;
        var age = today.Year - DateOfBirth.Year;
        if (DateOfBirth.Date > today.AddYears(-age)) age--;
        return age;
    }
}