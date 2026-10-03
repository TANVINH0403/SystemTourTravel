using MediatR;
using SystemTourTravel.BuildingBlocks.Results;

namespace SystemTourTravel.Modules.Auth.Application.Features.PermissionManagement.UpdatePermissionStatus;

public sealed record UpdatePermissionStatusCommand(int PermissionId, bool? IsActive)
    : IRequest<Result<PermissionResponse>>;
