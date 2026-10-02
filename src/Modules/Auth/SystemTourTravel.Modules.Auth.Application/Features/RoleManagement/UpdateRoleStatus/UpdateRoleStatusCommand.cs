using MediatR;
using SystemTourTravel.BuildingBlocks.Results;

namespace SystemTourTravel.Modules.Auth.Application.Features.RoleManagement.UpdateRoleStatus;

public sealed record UpdateRoleStatusCommand(int RoleId, bool? IsActive)
    : IRequest<Result<RoleResponse>>;
