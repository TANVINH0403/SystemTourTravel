using MediatR;
using SystemTourTravel.BuildingBlocks.Results;

namespace SystemTourTravel.Modules.Auth.Application.Features.UserAccessManagement.AssignUserRoles;

public sealed record AssignUserRolesCommand(
    Guid UserId,
    IReadOnlyCollection<int> RoleIds) : IRequest<Result<UserRolesResponse>>;
