using SystemTourTravel.Modules.Auth.Domain.Accounts;

namespace SystemTourTravel.Modules.Auth.Application.Abstractions.AccessControl;

public interface IAccountPermissionRepository
{
    Task<IReadOnlyCollection<AccountPermission>> GetByAccountIdAsync(
        Guid accountId,
        CancellationToken cancellationToken);

    Task<IReadOnlyCollection<string>> GetPermissionCodesByAccountIdAsync(
        Guid accountId,
        CancellationToken cancellationToken);

    void Add(AccountPermission accountPermission);

    void RemoveRange(IEnumerable<AccountPermission> accountPermissions);
}
