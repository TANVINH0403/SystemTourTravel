namespace SystemTourTravel.Modules.Auth.Domain.Users;

public sealed class RefreshToken
{
    private RefreshToken()
    {
    }

    private RefreshToken(
        Guid id,
        Guid userId,
        string tokenHash,
        string jwtId,
        DateTime expiresAt,
        DateTime createdAt)
    {
        Id = id;
        UserId = userId;
        TokenHash = tokenHash;
        JwtId = jwtId;
        ExpiresAt = expiresAt;
        CreatedAt = createdAt;
        IsUsed = false;
        IsRevoked = false;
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

    public static RefreshToken Create(
        Guid userId,
        string tokenHash,
        string jwtId,
        DateTime expiresAt,
        DateTime utcNow)
    {
        if (string.IsNullOrWhiteSpace(tokenHash))
        {
            throw new ArgumentException("Refresh token hash is required.", nameof(tokenHash));
        }

        if (string.IsNullOrWhiteSpace(jwtId))
        {
            throw new ArgumentException("JWT id is required.", nameof(jwtId));
        }

        return new RefreshToken(Guid.NewGuid(), userId, tokenHash, jwtId, expiresAt, utcNow);
    }

    public bool IsActive(DateTime utcNow)
    {
        return !IsUsed && !IsRevoked && ExpiresAt > utcNow;
    }

    public void MarkUsed(string replacedByTokenHash, DateTime utcNow)
    {
        if (string.IsNullOrWhiteSpace(replacedByTokenHash))
        {
            throw new ArgumentException("Replacement refresh token hash is required.", nameof(replacedByTokenHash));
        }

        IsUsed = true;
        ReplacedByTokenHash = replacedByTokenHash;
    }

    public void Revoke(DateTime utcNow)
    {
        IsRevoked = true;
        RevokedAt = utcNow;
    }
}
