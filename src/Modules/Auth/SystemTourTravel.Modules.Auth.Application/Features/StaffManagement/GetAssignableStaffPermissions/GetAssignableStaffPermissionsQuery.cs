using MediatR;
using SystemTourTravel.BuildingBlocks.Results;

namespace SystemTourTravel.Modules.Auth.Application.Features.StaffManagement.GetAssignableStaffPermissions;

public sealed record GetAssignableStaffPermissionsQuery
    : IRequest<Result<IReadOnlyCollection<AssignableStaffPermissionResponse>>>;
