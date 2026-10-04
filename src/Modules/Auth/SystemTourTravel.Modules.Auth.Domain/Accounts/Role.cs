namespace SystemTourTravel.Modules.Auth.Domain.Accounts;

public sealed class Role
{
    private Role()
    {
    }

    private Role(string code, string roleName, string? description)
    {
        Code = NormalizeCode(code);
        RoleName = NormalizeName(roleName);
        Description = NormalizeDescription(description);
        IsActive = true;
        IsSystem = false;
    }

    public int Id { get; private set; }

    public string Code { get; private set; } = string.Empty;

    public string RoleName { get; private set; } = string.Empty;

    public string? Description { get; private set; }

    public bool IsActive { get; private set; }

    public bool IsSystem { get; private set; }

    public int Version { get; private set; }

    public static Role Create(string code, string roleName, string? description)
    {
        return new Role(code, roleName, description);
    }

    public void Update(string roleName, string? description)
    {
        RoleName = NormalizeName(roleName);
        Description = NormalizeDescription(description);
        AdvanceVersion();
    }

    public void Activate()
    {
        IsActive = true;
        AdvanceVersion();
    }

    public void Deactivate()
    {
        if (IsSystem)
        {
            throw new InvalidOperationException("System role cannot be deactivated.");
        }

        IsActive = false;
        AdvanceVersion();
    }

    public void AdvanceVersion()
    {
        Version = checked(Version + 1);
    }

    private static string NormalizeCode(string code)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            throw new ArgumentException("Role code is required.", nameof(code));
        }

        return code.Trim().ToUpperInvariant();
    }

    private static string NormalizeName(string roleName)
    {
        if (string.IsNullOrWhiteSpace(roleName))
        {
            throw new ArgumentException("Role name is required.", nameof(roleName));
        }

        return roleName.Trim();
    }

    private static string? NormalizeDescription(string? description)
    {
        return string.IsNullOrWhiteSpace(description) ? null : description.Trim();
    }
}
