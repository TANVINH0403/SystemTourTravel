namespace SystemTourTravel.Modules.Auth.Application.Features.StaffManagement.GetAssignableStaffPermissions;

public sealed record AssignableStaffPermissionResponse(
    int PermissionId,
    string Code,
    string Name,
    string Group,
    string? Description);
