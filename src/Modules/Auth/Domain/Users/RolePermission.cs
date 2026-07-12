namespace SystemTourTravel.Modules.Auth.Domain.Users;

public sealed class RolePermission
{
    private RolePermission()
    {
    }

    public int RoleId { get; private set; }

    public int PermissionId { get; private set; }

    public DateTime CreatedAt { get; private set; }
}
