namespace SystemTourTravel.Modules.Auth.Domain.Users;

public sealed class ExternalLogin
{
    private ExternalLogin()
    {
    }

    public Guid Id { get; private set; }

    public Guid UserId { get; private set; }

    public string Provider { get; private set; } = string.Empty;

    public string ProviderUserId { get; private set; } = string.Empty;

    public string? ProviderEmail { get; private set; }

    public bool ProviderEmailVerified { get; private set; }

    public DateTime CreatedAt { get; private set; }

    public DateTime? LastLoginAt { get; private set; }
}
