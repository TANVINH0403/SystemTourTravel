using MediatR;
using SystemTourTravel.BuildingBlocks.Results;
using SystemTourTravel.Modules.Auth.Application.Abstractions.AccessControl;

namespace SystemTourTravel.Modules.Auth.Application.Features.StaffManagement.GetAssignableStaffPermissions;

public sealed class GetAssignableStaffPermissionsQueryHandler(
    IAssignableStaffPermissionReadService permissionReadService)
    : IRequestHandler<GetAssignableStaffPermissionsQuery, Result<IReadOnlyCollection<AssignableStaffPermissionResponse>>>
{
    public async Task<Result<IReadOnlyCollection<AssignableStaffPermissionResponse>>> Handle(
        GetAssignableStaffPermissionsQuery query,
        CancellationToken cancellationToken)
    {
        var permissions = await permissionReadService.GetAsync(
            StaffPermissionRules.GetAssignablePermissionCodes(),
            cancellationToken);

        return Result<IReadOnlyCollection<AssignableStaffPermissionResponse>>.Success(permissions);
    }
}
