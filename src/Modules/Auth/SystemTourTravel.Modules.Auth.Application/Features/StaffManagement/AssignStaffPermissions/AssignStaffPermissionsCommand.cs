
namespace SystemTourTravel.Modules.Auth.Application.Features.StaffManagement.AssignStaffPermissions;

public sealed record AssignStaffPermissionsCommand(
    Guid StaffId,
    IReadOnlyCollection<int> PermissionIds,
    int? ExpectedVersion = null) : IRequest<Result<StaffPermissionsResponse>>;
