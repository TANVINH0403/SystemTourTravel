using Microsoft.EntityFrameworkCore;
using SystemTourTravel.Modules.Auth.Application.Abstractions.AccessControl;
using SystemTourTravel.Modules.Auth.Domain.Accounts;

namespace SystemTourTravel.Modules.Auth.Infrastructure.Persistence.Repositories.AccessControl;

public sealed class RolePermissionRepository(AuthDbContext dbContext) : IRolePermissionRepository
{
    public async Task<IReadOnlyCollection<RolePermission>> GetByRoleIdAsync(
        int roleId,
        CancellationToken cancellationToken)
    {
        return await dbContext.RolePermissions
            .Where(rolePermission => rolePermission.RoleId == roleId)
            .ToArrayAsync(cancellationToken);
    }

    public void Add(RolePermission rolePermission)
    {
        dbContext.RolePermissions.Add(rolePermission);
    }

    public void RemoveRange(IEnumerable<RolePermission> rolePermissions)
    {
        dbContext.RolePermissions.RemoveRange(rolePermissions);
    }
}
