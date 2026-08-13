using MediatR;
using SystemTourTravel.BuildingBlocks.Results;

namespace SystemTourTravel.Modules.Auth.Application.Features.UserAccessManagement.AssignUserPermissions;

public sealed record AssignUserPermissionsCommand(
    Guid UserId,
    IReadOnlyCollection<int> PermissionIds) : IRequest<Result<UserPermissionsResponse>>;
