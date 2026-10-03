using SystemTourTravel.Modules.Auth.Domain.Accounts;

namespace SystemTourTravel.Modules.Auth.Application.Abstractions.AccessControl;

public interface IAccountRoleRepository
{
    Task<IReadOnlyCollection<AccountRole>> GetByAccountIdAsync(
        Guid accountId,
        CancellationToken cancellationToken);

    Task<IReadOnlyCollection<string>> GetRoleCodesByAccountIdAsync(
        Guid accountId,
        CancellationToken cancellationToken);

    Task<IReadOnlyCollection<string>> GetPermissionCodesByAccountIdAsync(
        Guid accountId,
        CancellationToken cancellationToken);

    Task<bool> HasRoleAsync(
        Guid accountId,
        string roleCode,
        CancellationToken cancellationToken);

    void Add(AccountRole accountRole);

    void RemoveRange(IEnumerable<AccountRole> accountRoles);
}
