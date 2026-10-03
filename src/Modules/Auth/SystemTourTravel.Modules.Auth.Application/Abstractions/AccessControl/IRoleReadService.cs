using SystemTourTravel.Modules.Auth.Application.Features.RoleManagement;

namespace SystemTourTravel.Modules.Auth.Application.Abstractions.AccessControl;

public interface IRoleReadService
{
    Task<IReadOnlyCollection<RoleResponse>> GetRolesAsync(
        bool includeInactive,
        CancellationToken cancellationToken);
}
