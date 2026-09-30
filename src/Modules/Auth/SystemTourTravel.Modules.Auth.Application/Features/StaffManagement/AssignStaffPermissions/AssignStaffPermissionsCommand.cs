using MediatR;
using SystemTourTravel.BuildingBlocks.Results;

namespace SystemTourTravel.Modules.Auth.Application.Features.StaffManagement.AssignStaffPermissions;

public sealed record AssignStaffPermissionsCommand(
    Guid StaffId,
    IReadOnlyCollection<int> PermissionIds) : IRequest<Result<StaffPermissionsResponse>>;
