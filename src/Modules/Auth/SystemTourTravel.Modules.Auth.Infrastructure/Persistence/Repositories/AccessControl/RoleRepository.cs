using Microsoft.EntityFrameworkCore;
using SystemTourTravel.Modules.Auth.Application.Abstractions.AccessControl;
using SystemTourTravel.Modules.Auth.Domain.Users;

namespace SystemTourTravel.Modules.Auth.Infrastructure.Persistence.Repositories.AccessControl;

public sealed class RoleRepository(AuthDbContext dbContext) : IRoleRepository
{
    public async Task<IReadOnlyCollection<Role>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await dbContext.Roles
            .OrderBy(role => role.Code)
            .ToArrayAsync(cancellationToken);
    }

    public async Task<IReadOnlyCollection<Role>> GetByIdsAsync(
        IReadOnlyCollection<int> ids,
        CancellationToken cancellationToken)
    {
        return await dbContext.Roles
            .Where(role => ids.Contains(role.Id))
            .ToArrayAsync(cancellationToken);
    }

    public Task<Role?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        return dbContext.Roles.SingleOrDefaultAsync(
            role => role.Id == id,
            cancellationToken);
    }

    public Task<Role?> GetByCodeAsync(string code, CancellationToken cancellationToken)
    {
        return dbContext.Roles.SingleOrDefaultAsync(
            role => role.Code == code,
            cancellationToken);
    }

    public Task<bool> ExistsByCodeAsync(string code, int? excludedRoleId, CancellationToken cancellationToken)
    {
        return dbContext.Roles.AnyAsync(
            role => role.Code == code && (!excludedRoleId.HasValue || role.Id != excludedRoleId.Value),
            cancellationToken);
    }

    public void Add(Role role)
    {
        dbContext.Roles.Add(role);
    }
}
