namespace SystemTourTravel.Modules.Auth.Domain.Users;

public sealed class Permission
{
    private Permission()
    {
    }

    public int Id { get; private set; }

    public string Code { get; private set; } = string.Empty;

    public string Name { get; private set; } = string.Empty;

    public string Group { get; private set; } = string.Empty;

    public string? Description { get; private set; }
}
