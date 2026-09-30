using Microsoft.EntityFrameworkCore;
using SystemTourTravel.Modules.Auth.Application.Abstractions.AccessControl;
using SystemTourTravel.Modules.Auth.Domain.Users;

namespace SystemTourTravel.Modules.Auth.Infrastructure.Persistence.Repositories.AccessControl;

public sealed class UserRoleRepository(AuthDbContext dbContext) : IUserRoleRepository
{
    public async Task<IReadOnlyCollection<UserRole>> GetByUserIdAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        return await dbContext.UserRoles
            .Where(userRole => userRole.UserId == userId)
            .ToArrayAsync(cancellationToken);
    }

    public async Task<IReadOnlyCollection<string>> GetRoleCodesByUserIdAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        return await dbContext.UserRoles
            .Where(userRole => userRole.UserId == userId)
            .Join(
                dbContext.Roles,
                userRole => userRole.RoleId,
                role => role.Id,
                (_, role) => role.Code)
            .ToArrayAsync(cancellationToken);
    }

    public async Task<IReadOnlyCollection<string>> GetPermissionCodesByUserIdAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        return await dbContext.UserRoles
            .Where(userRole => userRole.UserId == userId)
            .Join(
                dbContext.RolePermissions,
                userRole => userRole.RoleId,
                rolePermission => rolePermission.RoleId,
                (_, rolePermission) => rolePermission.PermissionId)
            .Join(
                dbContext.Permissions,
                permissionId => permissionId,
                permission => permission.Id,
                (_, permission) => permission.Code)
            .Distinct()
            .ToArrayAsync(cancellationToken);
    }

    public Task<bool> HasRoleAsync(
        Guid userId,
        string roleCode,
        CancellationToken cancellationToken)
    {
        var normalizedRoleCode = roleCode.Trim().ToUpperInvariant();

        return dbContext.UserRoles
            .Where(userRole => userRole.UserId == userId)
            .Join(
                dbContext.Roles,
                userRole => userRole.RoleId,
                role => role.Id,
                (_, role) => role.Code)
            .AnyAsync(code => code == normalizedRoleCode, cancellationToken);
    }

    public void Add(UserRole userRole)
    {
        dbContext.UserRoles.Add(userRole);
    }

    public void RemoveRange(IEnumerable<UserRole> userRoles)
    {
        dbContext.UserRoles.RemoveRange(userRoles);
    }
}
