namespace SystemTourTravel.Modules.Auth.Domain.Users;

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
    }

    public int Id { get; private set; }

    public string Code { get; private set; } = string.Empty;

    public string Name { get; private set; } = string.Empty;

    public string Group { get; private set; } = string.Empty;

    public string? Description { get; private set; }

    public static Permission Create(string code, string name, string group, string? description)
    {
        return new Permission(code, name, group, description);
    }

    public void Update(string name, string group, string? description)
    {
        Name = NormalizeName(name);
        Group = NormalizeGroup(group);
        Description = NormalizeDescription(description);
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
