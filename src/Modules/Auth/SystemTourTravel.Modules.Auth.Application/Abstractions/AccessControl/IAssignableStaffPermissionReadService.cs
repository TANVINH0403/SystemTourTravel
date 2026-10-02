using SystemTourTravel.Modules.Auth.Application.Features.StaffManagement.GetAssignableStaffPermissions;

namespace SystemTourTravel.Modules.Auth.Application.Abstractions.AccessControl;

public interface IAssignableStaffPermissionReadService
{
    Task<IReadOnlyCollection<AssignableStaffPermissionResponse>> GetAsync(
        IReadOnlyCollection<string> permissionCodes,
        CancellationToken cancellationToken);
}
