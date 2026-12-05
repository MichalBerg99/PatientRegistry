namespace PatientRegistry.Api.Domain;

public class User
{
    public Guid Id { get; private set; }
    public string UserName { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;

    private User()
    {
    }

    public User(string userName, string passwordHash)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userName, nameof(userName));
        ArgumentException.ThrowIfNullOrWhiteSpace(passwordHash, nameof(passwordHash));

        Id = Guid.NewGuid();
        UserName = userName.Trim();
        PasswordHash = passwordHash;
    }
}