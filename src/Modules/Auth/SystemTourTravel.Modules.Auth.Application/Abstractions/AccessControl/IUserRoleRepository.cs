using SystemTourTravel.Modules.Auth.Domain.Users;

namespace SystemTourTravel.Modules.Auth.Application.Abstractions.AccessControl;

public interface IUserRoleRepository
{
    Task<IReadOnlyCollection<UserRole>> GetByUserIdAsync(
        Guid userId,
        CancellationToken cancellationToken);

    Task<IReadOnlyCollection<string>> GetRoleCodesByUserIdAsync(Guid userId, CancellationToken cancellationToken);

    Task<IReadOnlyCollection<string>> GetPermissionCodesByUserIdAsync(
        Guid userId,
        CancellationToken cancellationToken);

    Task<bool> HasRoleAsync(
        Guid userId,
        string roleCode,
        CancellationToken cancellationToken);

    void Add(UserRole userRole);

    void RemoveRange(IEnumerable<UserRole> userRoles);
}
