using SystemTourTravel.Modules.Auth.Domain.Users;

namespace SystemTourTravel.Modules.Auth.Application.Abstractions.AccessControl;

public interface IUserPermissionRepository
{
    Task<IReadOnlyCollection<UserPermission>> GetByUserIdAsync(
        Guid userId,
        CancellationToken cancellationToken);

    Task<IReadOnlyCollection<string>> GetPermissionCodesByUserIdAsync(
        Guid userId,
        CancellationToken cancellationToken);

    void Add(UserPermission userPermission);

    void RemoveRange(IEnumerable<UserPermission> userPermissions);
}
