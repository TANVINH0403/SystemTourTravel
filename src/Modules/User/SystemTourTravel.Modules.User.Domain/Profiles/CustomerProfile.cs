namespace SystemTourTravel.Modules.User.Domain.Profiles;

public sealed class CustomerProfile
{
    public const int FullNameMaxLength = 150;
    public const int AvatarUrlMaxLength = 500;
    public const int AddressMaxLength = 255;
    public const int IdentityNumberMaxLength = 30;

    private CustomerProfile()
    {
    }

    private CustomerProfile(
        Guid userId,
        string fullName,
        DateOnly? dateOfBirth,
        string? avatarUrl,
        byte? gender,
        string? address,
        string? identityNumber,
        DateOnly utcToday)
    {
        if (userId == Guid.Empty)
        {
            throw new ArgumentException("User id is required.", nameof(userId));
        }

        UserId = userId;
        SetProfile(fullName, dateOfBirth, avatarUrl, gender, address, identityNumber, utcToday);
    }

    public Guid UserId { get; private set; }

    public string FullName { get; private set; } = string.Empty;

    public DateOnly? DateOfBirth { get; private set; }

    public string? AvatarUrl { get; private set; }

    public byte? Gender { get; private set; }

    public string? Address { get; private set; }

    public string? IdentityNumber { get; private set; }

    public static CustomerProfile Create(
        Guid userId,
        string fullName,
        DateOnly? dateOfBirth,
        string? avatarUrl,
        byte? gender,
        string? address,
        string? identityNumber,
        DateOnly utcToday)
    {
        return new CustomerProfile(
            userId,
            fullName,
            dateOfBirth,
            avatarUrl,
            gender,
            address,
            identityNumber,
            utcToday);
    }

    public void Update(
        string fullName,
        DateOnly? dateOfBirth,
        string? avatarUrl,
        byte? gender,
        string? address,
        string? identityNumber,
        DateOnly utcToday)
    {
        SetProfile(fullName, dateOfBirth, avatarUrl, gender, address, identityNumber, utcToday);
    }

    private void SetProfile(
        string fullName,
        DateOnly? dateOfBirth,
        string? avatarUrl,
        byte? gender,
        string? address,
        string? identityNumber,
        DateOnly utcToday)
    {
        FullName = NormalizeRequired(fullName, FullNameMaxLength, nameof(fullName));

        if (dateOfBirth is { } birthDate && birthDate > utcToday)
        {
            throw new ArgumentException("Date of birth cannot be in the future.", nameof(dateOfBirth));
        }

        DateOfBirth = dateOfBirth;
        AvatarUrl = NormalizeAvatarUrl(avatarUrl);

        if (gender is > 2)
        {
            throw new ArgumentOutOfRangeException(nameof(gender), "Gender must be 0, 1, 2 or null.");
        }

        Gender = gender;
        Address = NormalizeOptional(address, AddressMaxLength, nameof(address));
        IdentityNumber = NormalizeIdentityNumber(identityNumber);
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

    private static string? NormalizeAvatarUrl(string? value)
    {
        var normalized = NormalizeOptional(value, AvatarUrlMaxLength, nameof(value));
        if (normalized is null)
        {
            return null;
        }

        if (!Uri.TryCreate(normalized, UriKind.Absolute, out var uri)
            || !string.Equals(uri.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase)
            || string.IsNullOrWhiteSpace(uri.Host))
        {
            throw new ArgumentException("Avatar URL must be an absolute HTTPS URL.", nameof(value));
        }

        return normalized;
    }

    private static string? NormalizeIdentityNumber(string? value)
    {
        var normalized = NormalizeOptional(value, IdentityNumberMaxLength, nameof(value));
        if (normalized is null)
        {
            return null;
        }

        if (normalized.Any(character => character > 127))
        {
            throw new ArgumentException("Identity number must contain ASCII characters only.", nameof(value));
        }

        return normalized;
    }
}
