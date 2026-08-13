using MediatR;
using SystemTourTravel.BuildingBlocks.Results;

namespace SystemTourTravel.Modules.Auth.Application.Features.UserAccessManagement.GetUserPermissions;

public sealed record GetUserPermissionsQuery(Guid UserId) : IRequest<Result<UserPermissionsResponse>>;
