namespace SystemTourTravel.Modules.Auth.Domain.Users;

public sealed class UserOtp
{
    private UserOtp()
    {
    }

    private UserOtp(Guid id, Guid? userId, string purpose, string email, string codeHash, DateTime expiresAt, DateTime createdAt)
    {
        Id = id;
        UserId = userId;
        Purpose = purpose;
        Email = email;
        CodeHash = codeHash;
        ExpiresAt = expiresAt;
        AttemptCount = 0;
        CreatedAt = createdAt;
    }

    public Guid Id { get; private set; }

    public Guid? UserId { get; private set; }

    public string Purpose { get; private set; } = string.Empty;

    public string Email { get; private set; } = string.Empty;

    public string CodeHash { get; private set; } = string.Empty;

    public DateTime ExpiresAt { get; private set; }

    public DateTime? UsedAt { get; private set; }

    public int AttemptCount { get; private set; }

    public DateTime CreatedAt { get; private set; }

    public bool IsUsable(DateTime utcNow)
    {
        return UsedAt is null && utcNow <= ExpiresAt;
    }

    public static UserOtp CreateRegisterOtp(Guid userId, string email, string codeHash, DateTime expiresAt, DateTime utcNow)
    {
        return new UserOtp(Guid.NewGuid(), userId, "REGISTER", email.Trim().ToLowerInvariant(), codeHash, expiresAt, utcNow);
    }

    public static UserOtp CreateResetPasswordOtp(Guid userId, string email, string codeHash, DateTime expiresAt, DateTime utcNow)
    {
        return new UserOtp(Guid.NewGuid(), userId, "RESET_PASSWORD", email.Trim().ToLowerInvariant(), codeHash, expiresAt, utcNow);
    }

    public static UserOtp Restore(
        Guid id,
        Guid? userId,
        string purpose,
        string email,
        string codeHash,
        DateTime expiresAt,
        DateTime? usedAt,
        int attemptCount,
        DateTime createdAt)
    {
        return new UserOtp(id, userId, purpose, email, codeHash, expiresAt, createdAt)
        {
            UsedAt = usedAt,
            AttemptCount = attemptCount
        };
    }

    public void MarkUsed(DateTime utcNow)
    {
        UsedAt = utcNow;
    }

    public void IncreaseAttempt()
    {
        AttemptCount++;
    }
}
