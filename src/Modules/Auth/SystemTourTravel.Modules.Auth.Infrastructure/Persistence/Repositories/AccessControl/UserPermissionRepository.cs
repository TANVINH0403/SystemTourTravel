using Microsoft.EntityFrameworkCore;
using SystemTourTravel.Modules.Auth.Application.Abstractions.AccessControl;
using SystemTourTravel.Modules.Auth.Domain.Users;

namespace SystemTourTravel.Modules.Auth.Infrastructure.Persistence.Repositories.AccessControl;

public sealed class UserPermissionRepository(AuthDbContext dbContext) : IUserPermissionRepository
{
    public async Task<IReadOnlyCollection<UserPermission>> GetByUserIdAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        return await dbContext.UserPermissions
            .Where(userPermission => userPermission.UserId == userId)
            .ToArrayAsync(cancellationToken);
    }

    public async Task<IReadOnlyCollection<string>> GetPermissionCodesByUserIdAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        return await dbContext.UserPermissions
            .Where(userPermission => userPermission.UserId == userId)
            .Join(
                dbContext.Permissions,
                userPermission => userPermission.PermissionId,
                permission => permission.Id,
                (_, permission) => permission.Code)
            .Distinct()
            .ToArrayAsync(cancellationToken);
    }

    public void Add(UserPermission userPermission)
    {
        dbContext.UserPermissions.Add(userPermission);
    }

    public void RemoveRange(IEnumerable<UserPermission> userPermissions)
    {
        dbContext.UserPermissions.RemoveRange(userPermissions);
    }
}
