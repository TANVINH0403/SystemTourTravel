namespace SystemTourTravel.Modules.Auth.Domain.Users;

public sealed class RolePermission
{
    private RolePermission()
    {
    }

    private RolePermission(int roleId, int permissionId, DateTime createdAt)
    {
        RoleId = roleId;
        PermissionId = permissionId;
        CreatedAt = createdAt;
    }

    public int RoleId { get; private set; }

    public int PermissionId { get; private set; }

    public DateTime CreatedAt { get; private set; }

    public static RolePermission Create(int roleId, int permissionId, DateTime utcNow)
    {
        return new RolePermission(roleId, permissionId, utcNow);
    }
}
