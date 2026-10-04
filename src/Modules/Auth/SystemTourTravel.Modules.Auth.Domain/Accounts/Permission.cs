namespace SystemTourTravel.Modules.Auth.Domain.Accounts;

public sealed class Permission
{
    private Permission()
    {
    }

    private Permission(string code, string name, string group, string? description)
    {
        Code = NormalizeCode(code);
        Name = NormalizeName(name);
        Group = NormalizeGroup(group);
        Description = NormalizeDescription(description);
        IsActive = true;
        IsSystem = false;
    }

    public int Id { get; private set; }

    public string Code { get; private set; } = string.Empty;

    public string Name { get; private set; } = string.Empty;

    public string Group { get; private set; } = string.Empty;

    public string? Description { get; private set; }

    public bool IsActive { get; private set; }

    public bool IsSystem { get; private set; }

    public int Version { get; private set; }

    public static Permission Create(string code, string name, string group, string? description)
    {
        return new Permission(code, name, group, description);
    }

    public void Update(string name, string group, string? description)
    {
        Name = NormalizeName(name);
        Group = NormalizeGroup(group);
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
            throw new InvalidOperationException("System permission cannot be deactivated.");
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
            throw new ArgumentException("Permission code is required.", nameof(code));
        }

        return code.Trim().ToUpperInvariant();
    }

    private static string NormalizeName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Permission name is required.", nameof(name));
        }

        return name.Trim();
    }

    private static string NormalizeGroup(string group)
    {
        if (string.IsNullOrWhiteSpace(group))
        {
            throw new ArgumentException("Permission group is required.", nameof(group));
        }

        return group.Trim().ToUpperInvariant();
    }

    private static string? NormalizeDescription(string? description)
    {
        return string.IsNullOrWhiteSpace(description) ? null : description.Trim();
    }
}
