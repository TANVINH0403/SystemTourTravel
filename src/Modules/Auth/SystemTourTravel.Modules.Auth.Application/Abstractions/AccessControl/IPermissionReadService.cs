using SystemTourTravel.Modules.Auth.Application.Features.PermissionManagement;

namespace SystemTourTravel.Modules.Auth.Application.Abstractions.AccessControl;

public interface IPermissionReadService
{
    Task<IReadOnlyCollection<PermissionResponse>> GetPermissionsAsync(
        bool includeInactive,
        CancellationToken cancellationToken);
}
