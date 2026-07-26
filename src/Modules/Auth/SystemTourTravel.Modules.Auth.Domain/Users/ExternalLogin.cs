namespace SystemTourTravel.Modules.Auth.Domain.Users;

public sealed class ExternalLogin
{
    private ExternalLogin()
    {
    }

    private ExternalLogin(
        Guid id,
        Guid userId,
        string provider,
        string providerUserId,
        string? providerEmail,
        bool providerEmailVerified,
        DateTime createdAt)
    {
        Id = id;
        UserId = userId;
        Provider = provider;
        ProviderUserId = providerUserId;
        ProviderEmail = providerEmail;
        ProviderEmailVerified = providerEmailVerified;
        CreatedAt = createdAt;
        LastLoginAt = createdAt;
    }

    public Guid Id { get; private set; }

    public Guid UserId { get; private set; }

    public string Provider { get; private set; } = string.Empty;

    public string ProviderUserId { get; private set; } = string.Empty;

    public string? ProviderEmail { get; private set; }

    public bool ProviderEmailVerified { get; private set; }

    public DateTime CreatedAt { get; private set; }

    public DateTime? LastLoginAt { get; private set; }

    public static ExternalLogin Create(
        Guid userId,
        string provider,
        string providerUserId,
        string? providerEmail,
        bool providerEmailVerified,
        DateTime utcNow)
    {
        if (string.IsNullOrWhiteSpace(provider))
        {
            throw new ArgumentException("Provider is required.", nameof(provider));
        }

        if (string.IsNullOrWhiteSpace(providerUserId))
        {
            throw new ArgumentException("Provider user id is required.", nameof(providerUserId));
        }

        return new ExternalLogin(
            Guid.NewGuid(),
            userId,
            provider.Trim().ToUpperInvariant(),
            providerUserId,
            providerEmail?.Trim().ToLowerInvariant(),
            providerEmailVerified,
            utcNow);
    }

    public void MarkLoggedIn(DateTime utcNow)
    {
        LastLoginAt = utcNow;
    }
}
