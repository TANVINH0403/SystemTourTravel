using Microsoft.EntityFrameworkCore;
using SystemTourTravel.Modules.Auth.Application.Abstractions.AccessControl;
using SystemTourTravel.Modules.Auth.Domain.Users;

namespace SystemTourTravel.Modules.Auth.Infrastructure.Persistence.Repositories.AccessControl;

public sealed class PermissionRepository(AuthDbContext dbContext) : IPermissionRepository
{
    public async Task<IReadOnlyCollection<Permission>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await dbContext.Permissions
            .OrderBy(permission => permission.Group)
            .ThenBy(permission => permission.Code)
            .ToArrayAsync(cancellationToken);
    }

    public async Task<IReadOnlyCollection<Permission>> GetByIdsAsync(
        IReadOnlyCollection<int> ids,
        CancellationToken cancellationToken)
    {
        return await dbContext.Permissions
            .Where(permission => ids.Contains(permission.Id))
            .ToArrayAsync(cancellationToken);
    }

    public Task<Permission?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        return dbContext.Permissions.SingleOrDefaultAsync(
            permission => permission.Id == id,
            cancellationToken);
    }

    public Task<bool> ExistsByCodeAsync(string code, int? excludedPermissionId, CancellationToken cancellationToken)
    {
        return dbContext.Permissions.AnyAsync(
            permission =>
                permission.Code == code
                && (!excludedPermissionId.HasValue || permission.Id != excludedPermissionId.Value),
            cancellationToken);
    }

    public void Add(Permission permission)
    {
        dbContext.Permissions.Add(permission);
    }
}
