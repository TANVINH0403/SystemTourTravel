using MediatR;
using SystemTourTravel.BuildingBlocks.Results;
using SystemTourTravel.Modules.Auth.Application.Features.UserAccessManagement.AssignUserPermissions;

namespace SystemTourTravel.Modules.Auth.Application.Features.UserAccessManagement.GetUserPermissions;

public sealed record GetUserPermissionsQuery(Guid UserId) : IRequest<Result<UserPermissionsResponse>>;
