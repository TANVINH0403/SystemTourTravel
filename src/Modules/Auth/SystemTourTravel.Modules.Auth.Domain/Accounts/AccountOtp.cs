namespace SystemTourTravel.Modules.Auth.Domain.Accounts;

public sealed class AccountOtp
{
    private AccountOtp()
    {
    }

    private AccountOtp(Guid id, Guid? accountId, string purpose, string email, string codeHash, DateTime expiresAt, DateTime createdAt)
    {
        Id = id;
        AccountId = accountId;
        Purpose = purpose;
        Email = email;
        CodeHash = codeHash;
        ExpiresAt = expiresAt;
        AttemptCount = 0;
        CreatedAt = createdAt;
    }

    public Guid Id { get; private set; }

    public Guid? AccountId { get; private set; }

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

    public static AccountOtp CreateRegisterOtp(Guid accountId, string email, string codeHash, DateTime expiresAt, DateTime utcNow)
    {
        return Create(accountId, AccountOtpPurposes.Register, email, codeHash, expiresAt, utcNow);
    }

    public static AccountOtp CreateResetPasswordOtp(Guid accountId, string email, string codeHash, DateTime expiresAt, DateTime utcNow)
    {
        return Create(accountId, AccountOtpPurposes.ResetPassword, email, codeHash, expiresAt, utcNow);
    }

    public static AccountOtp Restore(
        Guid id,
        Guid? accountId,
        string purpose,
        string email,
        string codeHash,
        DateTime expiresAt,
        DateTime? usedAt,
        int attemptCount,
        DateTime createdAt)
    {
        return new AccountOtp(id, accountId, purpose, email, codeHash, expiresAt, createdAt)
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

    private static AccountOtp Create(
        Guid accountId,
        string purpose,
        string email,
        string codeHash,
        DateTime expiresAt,
        DateTime utcNow)
    {
        if (accountId == Guid.Empty)
        {
            throw new ArgumentException("Account id is required.", nameof(accountId));
        }

        if (string.IsNullOrWhiteSpace(email))
        {
            throw new ArgumentException("Email is required.", nameof(email));
        }

        if (string.IsNullOrWhiteSpace(codeHash))
        {
            throw new ArgumentException("OTP code hash is required.", nameof(codeHash));
        }

        return new AccountOtp(
            Guid.NewGuid(),
            accountId,
            purpose,
            email.Trim().ToLowerInvariant(),
            codeHash,
            expiresAt,
            utcNow);
    }
}
