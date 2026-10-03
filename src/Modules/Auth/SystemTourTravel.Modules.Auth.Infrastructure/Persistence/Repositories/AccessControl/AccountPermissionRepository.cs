using Microsoft.EntityFrameworkCore;
using SystemTourTravel.Modules.Auth.Application.Abstractions.AccessControl;
using SystemTourTravel.Modules.Auth.Domain.Accounts;

namespace SystemTourTravel.Modules.Auth.Infrastructure.Persistence.Repositories.AccessControl;

public sealed class AccountPermissionRepository(AuthDbContext dbContext) : IAccountPermissionRepository
{
    public async Task<IReadOnlyCollection<AccountPermission>> GetByAccountIdAsync(
        Guid accountId,
        CancellationToken cancellationToken)
    {
        return await dbContext.AccountPermissions
            .Where(accountPermission => accountPermission.AccountId == accountId)
            .ToArrayAsync(cancellationToken);
    }

    public async Task<IReadOnlyCollection<string>> GetPermissionCodesByAccountIdAsync(
        Guid accountId,
        CancellationToken cancellationToken)
    {
        return await dbContext.AccountPermissions
            .Where(accountPermission => accountPermission.AccountId == accountId)
            .Join(
                dbContext.Permissions.Where(permission => permission.IsActive),
                accountPermission => accountPermission.PermissionId,
                permission => permission.Id,
                (_, permission) => permission.Code)
            .Distinct()
            .ToArrayAsync(cancellationToken);
    }

    public void Add(AccountPermission accountPermission)
    {
        dbContext.AccountPermissions.Add(accountPermission);
    }

    public void RemoveRange(IEnumerable<AccountPermission> accountPermissions)
    {
        dbContext.AccountPermissions.RemoveRange(accountPermissions);
    }
}
