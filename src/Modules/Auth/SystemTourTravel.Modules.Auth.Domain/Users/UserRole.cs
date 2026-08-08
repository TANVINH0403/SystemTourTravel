namespace SystemTourTravel.Modules.Auth.Domain.Users;

public sealed class UserRole
{
    private UserRole()
    {
    }

    private UserRole(Guid userId, int roleId, DateTime createdAt)
    {
        UserId = userId;
        RoleId = roleId;
        CreatedAt = createdAt;
    }

    public Guid UserId { get; private set; }

    public int RoleId { get; private set; }

    public DateTime CreatedAt { get; private set; }

    public static UserRole Create(Guid userId, int roleId, DateTime utcNow)
    {
        return new UserRole(userId, roleId, utcNow);
    }
}
