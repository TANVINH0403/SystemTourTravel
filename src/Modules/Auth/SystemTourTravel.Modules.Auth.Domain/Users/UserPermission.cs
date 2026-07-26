namespace SystemTourTravel.Modules.Auth.Domain.Users;

public sealed class UserPermission
{
    private UserPermission()
    {
    }

    private UserPermission(Guid userId, int permissionId, DateTime createdAt)
    {
        UserId = userId;
        PermissionId = permissionId;
        CreatedAt = createdAt;
    }

    public Guid UserId { get; private set; }

    public int PermissionId { get; private set; }

    public DateTime CreatedAt { get; private set; }

    public static UserPermission Create(Guid userId, int permissionId, DateTime utcNow)
    {
        return new UserPermission(userId, permissionId, utcNow);
    }
}
