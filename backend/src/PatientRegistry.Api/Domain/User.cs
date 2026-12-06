namespace PatientRegistry.Api.Domain;

public class User
{
    public Guid Id { get; private set; }
    public string Username { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;

    private User()
    {
    }

    public User(string username, string passwordHash)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(username, nameof(username));
        ArgumentException.ThrowIfNullOrWhiteSpace(passwordHash, nameof(passwordHash));

        Id = Guid.NewGuid();
        Username = username.Trim();
        PasswordHash = passwordHash;
    }
}