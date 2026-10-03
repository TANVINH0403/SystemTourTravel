using Microsoft.EntityFrameworkCore;
using SystemTourTravel.Modules.Auth.Application.Abstractions.AccessControl;
using SystemTourTravel.Modules.Auth.Domain.Accounts;

namespace SystemTourTravel.Modules.Auth.Infrastructure.Persistence.Repositories.AccessControl;

public sealed class AccountRoleRepository(AuthDbContext dbContext) : IAccountRoleRepository
{
    public async Task<IReadOnlyCollection<AccountRole>> GetByAccountIdAsync(
        Guid accountId,
        CancellationToken cancellationToken)
    {
        return await dbContext.AccountRoles
            .Where(accountRole => accountRole.AccountId == accountId)
            .ToArrayAsync(cancellationToken);
    }

    public async Task<IReadOnlyCollection<string>> GetRoleCodesByAccountIdAsync(
        Guid accountId,
        CancellationToken cancellationToken)
    {
        return await dbContext.AccountRoles
            .Where(accountRole => accountRole.AccountId == accountId)
            .Join(
                dbContext.Roles,
                accountRole => accountRole.RoleId,
                role => role.Id,
                (_, role) => role)
            .Where(role => role.IsActive)
            .Select(role => role.Code)
            .ToArrayAsync(cancellationToken);
    }

    public async Task<IReadOnlyCollection<string>> GetPermissionCodesByAccountIdAsync(
        Guid accountId,
        CancellationToken cancellationToken)
    {
        return await dbContext.AccountRoles
            .Where(accountRole => accountRole.AccountId == accountId)
            .Join(
                dbContext.Roles.Where(role => role.IsActive),
                accountRole => accountRole.RoleId,
                role => role.Id,
                (accountRole, _) => accountRole)
            .Join(
                dbContext.RolePermissions,
                accountRole => accountRole.RoleId,
                rolePermission => rolePermission.RoleId,
                (_, rolePermission) => rolePermission.PermissionId)
            .Join(
                dbContext.Permissions.Where(permission => permission.IsActive),
                permissionId => permissionId,
                permission => permission.Id,
                (_, permission) => permission.Code)
            .Distinct()
            .ToArrayAsync(cancellationToken);
    }

    public Task<bool> HasRoleAsync(
        Guid accountId,
        string roleCode,
        CancellationToken cancellationToken)
    {
        var normalizedRoleCode = roleCode.Trim().ToUpperInvariant();

        return dbContext.AccountRoles
            .Where(accountRole => accountRole.AccountId == accountId)
            .Join(
                dbContext.Roles.Where(role => role.IsActive),
                accountRole => accountRole.RoleId,
                role => role.Id,
                (_, role) => role.Code)
            .AnyAsync(code => code == normalizedRoleCode, cancellationToken);
    }

    public void Add(AccountRole accountRole)
    {
        dbContext.AccountRoles.Add(accountRole);
    }

    public void RemoveRange(IEnumerable<AccountRole> accountRoles)
    {
        dbContext.AccountRoles.RemoveRange(accountRoles);
    }
}
