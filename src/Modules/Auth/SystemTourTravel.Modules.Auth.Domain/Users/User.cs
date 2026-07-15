namespace SystemTourTravel.Modules.Auth.Domain.Users;

public sealed class User
{
    private User()
    {
    }

    private User(Guid id, string email, string passwordHash, string? phoneNumber, DateTime createdAt)
    {
        Id = id;
        Email = email;
        EmailVerified = false;
        PasswordHash = passwordHash;
        PhoneNumber = phoneNumber;
        Status = UserStatus.PendingVerification;
        CreatedAt = createdAt;
        IsDeleted = false;
    }

    public Guid Id { get; private set; }

    public string Email { get; private set; } = string.Empty;

    public bool EmailVerified { get; private set; }

    public string? PasswordHash { get; private set; }

    public string? PhoneNumber { get; private set; }

    public UserStatus Status { get; private set; }

    public DateTime CreatedAt { get; private set; }

    public DateTime? UpdatedAt { get; private set; }

    public bool IsDeleted { get; private set; }

    public DateTime? DeletedAt { get; private set; }

    public static User RegisterWithPassword(string email, string passwordHash, string? phoneNumber, DateTime utcNow)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            throw new ArgumentException("Email is required.", nameof(email));
        }

        if (string.IsNullOrWhiteSpace(passwordHash))
        {
            throw new ArgumentException("Password hash is required.", nameof(passwordHash));
        }

        return new User(Guid.NewGuid(), email.Trim().ToLowerInvariant(), passwordHash, phoneNumber, utcNow);
    }

    public void ConfirmEmail(DateTime utcNow)
    {
        if (IsDeleted)
        {
            throw new InvalidOperationException("Deleted user cannot be activated.");
        }

        EmailVerified = true;
        Status = UserStatus.Active;
        UpdatedAt = utcNow;
    }
}
