using SystemTourTravel.Modules.Auth.Domain.Accounts;

namespace SystemTourTravel.Modules.Auth.Application.Abstractions.AccessControl;

public interface IPermissionRepository
{
    Task<IReadOnlyCollection<Permission>> GetByIdsAsync(
        IReadOnlyCollection<int> ids,
        CancellationToken cancellationToken);

    Task<Permission?> GetByIdAsync(int id, CancellationToken cancellationToken);

    Task<bool> ExistsByCodeAsync(string code, int? excludedPermissionId, CancellationToken cancellationToken);

    void Add(Permission permission);
}
