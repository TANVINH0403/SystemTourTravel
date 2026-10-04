
namespace SystemTourTravel.Modules.Auth.Application.Features.RoleManagement.UpdateRoleStatus;

public sealed record UpdateRoleStatusCommand(int RoleId, bool? IsActive, int? ExpectedVersion = null)
    : IRequest<Result<RoleResponse>>;
