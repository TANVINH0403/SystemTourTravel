namespace SystemTourTravel.Modules.Auth.Domain.Accounts;

public sealed class Account
{
    private Account()
    {
    }

    private Account(
        Guid id,
        string email,
        string? passwordHash,
        string? phoneNumber,
        bool emailVerified,
        AccountStatus status,
        DateTime createdAt)
    {
        Id = id;
        Email = NormalizeEmail(email);
        PasswordHash = passwordHash;
        EmailVerified = emailVerified;
        PhoneNumber = phoneNumber;
        Status = status;
        CreatedAt = createdAt;
        IsDeleted = false;
    }

    public Guid Id { get; private set; }

    public string Email { get; private set; } = string.Empty;

    public bool EmailVerified { get; private set; }

    public string? PasswordHash { get; private set; }

    public string? PhoneNumber { get; private set; }

    public AccountStatus Status { get; private set; }

    public DateTime CreatedAt { get; private set; }

    public DateTime? UpdatedAt { get; private set; }

    public int Version { get; private set; }

    public bool IsDeleted { get; private set; }

    public DateTime? DeletedAt { get; private set; }

    public Guid? DeletedByAccountId { get; private set; }

    public string? DeletionReason { get; private set; }

    public static Account RegisterWithPassword(string email, string passwordHash, string? phoneNumber, DateTime utcNow)
    {
        if (string.IsNullOrWhiteSpace(passwordHash))
        {
            throw new ArgumentException("Password hash is required.", nameof(passwordHash));
        }

        return new Account(
            Guid.NewGuid(),
            email,
            passwordHash,
            phoneNumber,
            emailVerified: false,
            AccountStatus.PendingVerification,
            utcNow);
    }

    public static Account RegisterExternal(string email, string? phoneNumber, DateTime utcNow)
    {
        return new Account(
            Guid.NewGuid(),
            email,
            passwordHash: null,
            phoneNumber,
            emailVerified: true,
            AccountStatus.Active,
            utcNow);
    }

    public void ConfirmEmail(DateTime utcNow)
    {
        EnsureNotDeleted("Deleted account cannot be activated.");

        EmailVerified = true;
        if (Status != AccountStatus.Locked)
        {
            Status = AccountStatus.Active;
        }

        UpdatedAt = utcNow;
        AdvanceVersion();
    }

    public void ChangePassword(string passwordHash, DateTime utcNow)
    {
        if (string.IsNullOrWhiteSpace(passwordHash))
        {
            throw new ArgumentException("Password hash is required.", nameof(passwordHash));
        }

        EnsureNotDeleted("Deleted account password cannot be changed.");

        PasswordHash = passwordHash;
        UpdatedAt = utcNow;
        AdvanceVersion();
    }

    public void Lock(DateTime utcNow)
    {
        EnsureNotDeleted("Deleted account cannot be locked.");

        Status = AccountStatus.Locked;
        UpdatedAt = utcNow;
        AdvanceVersion();
    }

    public void Unlock(DateTime utcNow)
    {
        EnsureNotDeleted("Deleted account cannot be unlocked.");

        Status = EmailVerified ? AccountStatus.Active : AccountStatus.PendingVerification;
        UpdatedAt = utcNow;
        AdvanceVersion();
    }

    public void SoftDelete(Guid deletedByAccountId, string reason, DateTime utcNow)
    {
        if (deletedByAccountId == Guid.Empty)
        {
            throw new ArgumentException("Deleting account id is required.", nameof(deletedByAccountId));
        }

        if (string.IsNullOrWhiteSpace(reason))
        {
            throw new ArgumentException("Deletion reason is required.", nameof(reason));
        }

        var normalizedReason = reason.Trim();
        if (normalizedReason.Length > 500)
        {
            throw new ArgumentException("Deletion reason must not exceed 500 characters.", nameof(reason));
        }

        if (IsDeleted)
        {
            throw new InvalidOperationException("Account is already deleted.");
        }

        IsDeleted = true;
        DeletedAt = utcNow;
        DeletedByAccountId = deletedByAccountId;
        DeletionReason = normalizedReason;
        Status = AccountStatus.Locked;
        UpdatedAt = utcNow;
        AdvanceVersion();
    }

    public void Restore(DateTime utcNow)
    {
        if (!IsDeleted)
        {
            throw new InvalidOperationException("Account is not deleted.");
        }

        IsDeleted = false;
        DeletedAt = null;
        DeletedByAccountId = null;
        DeletionReason = null;
        Status = AccountStatus.Locked;
        UpdatedAt = utcNow;
        AdvanceVersion();
    }

    public void AdvanceVersion()
    {
        Version = checked(Version + 1);
    }

    public bool CanSignInWithPassword()
    {
        return CanSignIn()
            && !string.IsNullOrWhiteSpace(PasswordHash);
    }

    public bool CanSignIn()
    {
        return !IsDeleted
            && EmailVerified
            && Status == AccountStatus.Active;
    }

    private static string NormalizeEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            throw new ArgumentException("Email is required.", nameof(email));
        }

        return email.Trim().ToLowerInvariant();
    }

    private void EnsureNotDeleted(string errorMessage)
    {
        if (IsDeleted)
        {
            throw new InvalidOperationException(errorMessage);
        }
    }
}
