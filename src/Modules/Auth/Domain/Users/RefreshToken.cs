namespace SystemTourTravel.Modules.Auth.Domain.Users;

public sealed class RefreshToken
{
    private RefreshToken()
    {
    }

    public Guid Id { get; private set; }

    public Guid UserId { get; private set; }

    public string TokenHash { get; private set; } = string.Empty;

    public string JwtId { get; private set; } = string.Empty;

    public DateTime ExpiresAt { get; private set; }

    public DateTime CreatedAt { get; private set; }

    public bool IsUsed { get; private set; }

    public bool IsRevoked { get; private set; }

    public string? ReplacedByTokenHash { get; private set; }

    public DateTime? RevokedAt { get; private set; }
}
