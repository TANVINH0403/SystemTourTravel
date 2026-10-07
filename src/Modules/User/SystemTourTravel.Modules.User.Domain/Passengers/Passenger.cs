namespace SystemTourTravel.Modules.User.Domain.Passengers;

public sealed class Passenger
{
    public const int FullNameMaxLength = 150;
    public const int IdentityNumberMaxLength = 30;
    public const int PhoneNumberMaxLength = 15;
    public const int RelationshipMaxLength = 50;

    private Passenger()
    {
    }

    private Passenger(
        Guid id,
        Guid userId,
        string fullName,
        DateOnly? dateOfBirth,
        byte? gender,
        string? identityNumber,
        string? phoneNumber,
        string? relationship,
        DateOnly utcToday,
        DateTime utcNow)
    {
        if (id == Guid.Empty)
        {
            throw new ArgumentException("Passenger id is required.", nameof(id));
        }

        if (userId == Guid.Empty)
        {
            throw new ArgumentException("User id is required.", nameof(userId));
        }

        Id = id;
        UserId = userId;
        CreatedAt = NormalizeUtc(utcNow, nameof(utcNow));
        SetDetails(fullName, dateOfBirth, gender, identityNumber, phoneNumber, relationship, utcToday);
    }

    public Guid Id { get; private set; }

    public Guid UserId { get; private set; }

    public string FullName { get; private set; } = string.Empty;

    public DateOnly? DateOfBirth { get; private set; }

    public byte? Gender { get; private set; }

    public string? IdentityNumber { get; private set; }

    public string? PhoneNumber { get; private set; }

    public string? Relationship { get; private set; }

    public DateTime CreatedAt { get; private set; }

    public DateTime? UpdatedAt { get; private set; }

    public bool IsDeleted { get; private set; }

    public DateTime? DeletedAt { get; private set; }

    public static Passenger Create(
        Guid id,
        Guid userId,
        string fullName,
        DateOnly? dateOfBirth,
        byte? gender,
        string? identityNumber,
        string? phoneNumber,
        string? relationship,
        DateOnly utcToday,
        DateTime utcNow)
    {
        return new Passenger(
            id,
            userId,
            fullName,
            dateOfBirth,
            gender,
            identityNumber,
            phoneNumber,
            relationship,
            utcToday,
            utcNow);
    }

    public void Update(
        string fullName,
        DateOnly? dateOfBirth,
        byte? gender,
        string? identityNumber,
        string? phoneNumber,
        string? relationship,
        DateOnly utcToday,
        DateTime utcNow)
    {
        EnsureActive();
        SetDetails(fullName, dateOfBirth, gender, identityNumber, phoneNumber, relationship, utcToday);
        UpdatedAt = NormalizeUtc(utcNow, nameof(utcNow));
    }

    public void SoftDelete(DateTime utcNow)
    {
        EnsureActive();
        var timestamp = NormalizeUtc(utcNow, nameof(utcNow));
        IsDeleted = true;
        UpdatedAt = timestamp;
        DeletedAt = timestamp;
    }

    private void SetDetails(
        string fullName,
        DateOnly? dateOfBirth,
        byte? gender,
        string? identityNumber,
        string? phoneNumber,
        string? relationship,
        DateOnly utcToday)
    {
        FullName = NormalizeRequired(fullName, FullNameMaxLength, nameof(fullName));

        if (dateOfBirth is { } birthDate && birthDate > utcToday)
        {
            throw new ArgumentException("Date of birth cannot be in the future.", nameof(dateOfBirth));
        }

        if (gender is > 2)
        {
            throw new ArgumentOutOfRangeException(nameof(gender), "Gender must be 0, 1, 2 or null.");
        }

        DateOfBirth = dateOfBirth;
        Gender = gender;
        IdentityNumber = NormalizeAscii(identityNumber, IdentityNumberMaxLength, nameof(identityNumber));
        PhoneNumber = NormalizeAscii(phoneNumber, PhoneNumberMaxLength, nameof(phoneNumber));
        Relationship = NormalizeOptional(relationship, RelationshipMaxLength, nameof(relationship));
    }

    private void EnsureActive()
    {
        if (IsDeleted)
        {
            throw new InvalidOperationException("A deleted passenger cannot be changed.");
        }
    }

    private static string NormalizeRequired(string value, int maxLength, string parameterName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("Value is required.", parameterName);
        }

        var normalized = value.Trim();
        if (normalized.Length > maxLength)
        {
            throw new ArgumentException($"Value must not exceed {maxLength} characters.", parameterName);
        }

        return normalized;
    }

    private static string? NormalizeOptional(string? value, int maxLength, string parameterName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        var normalized = value.Trim();
        if (normalized.Length > maxLength)
        {
            throw new ArgumentException($"Value must not exceed {maxLength} characters.", parameterName);
        }

        return normalized;
    }

    private static string? NormalizeAscii(string? value, int maxLength, string parameterName)
    {
        var normalized = NormalizeOptional(value, maxLength, parameterName);
        if (normalized?.Any(character => character > 127) == true)
        {
            throw new ArgumentException("Value must contain ASCII characters only.", parameterName);
        }

        return normalized;
    }

    private static DateTime NormalizeUtc(DateTime value, string parameterName)
    {
        if (value.Kind != DateTimeKind.Utc)
        {
            throw new ArgumentException("Timestamp must be UTC.", parameterName);
        }

        return new DateTime(
            value.Ticks - value.Ticks % TimeSpan.TicksPerSecond,
            DateTimeKind.Utc);
    }
}
