namespace SystemTourTravel.Modules.Auth.Domain.Accounts;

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
        if (roleId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(roleId), "Role id must be greater than zero.");
        }

        if (permissionId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(permissionId), "Permission id must be greater than zero.");
        }

        return new RolePermission(roleId, permissionId, utcNow);
    }
}
