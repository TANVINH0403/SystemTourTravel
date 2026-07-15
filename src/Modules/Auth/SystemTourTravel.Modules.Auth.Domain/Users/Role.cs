namespace SystemTourTravel.Modules.Auth.Domain.Users;

public sealed class Role
{
    private Role()
    {
    }

    public int Id { get; private set; }

    public string Code { get; private set; } = string.Empty;

    public string RoleName { get; private set; } = string.Empty;

    public string? Description { get; private set; }
}
