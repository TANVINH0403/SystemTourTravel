using SystemTourTravel.Modules.Auth.Domain.Users;

namespace SystemTourTravel.Modules.Auth.Application.Abstractions.AccessControl;

public interface IRolePermissionRepository
{
    Task<IReadOnlyCollection<RolePermission>> GetByRoleIdAsync(
        int roleId,
        CancellationToken cancellationToken);

    void Add(RolePermission rolePermission);

    void RemoveRange(IEnumerable<RolePermission> rolePermissions);
}
