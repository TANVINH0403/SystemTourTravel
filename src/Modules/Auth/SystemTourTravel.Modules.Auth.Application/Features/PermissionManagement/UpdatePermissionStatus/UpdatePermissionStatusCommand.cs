
namespace SystemTourTravel.Modules.Auth.Application.Features.PermissionManagement.UpdatePermissionStatus;

public sealed record UpdatePermissionStatusCommand(int PermissionId, bool? IsActive, int? ExpectedVersion = null)
    : IRequest<Result<PermissionResponse>>;
