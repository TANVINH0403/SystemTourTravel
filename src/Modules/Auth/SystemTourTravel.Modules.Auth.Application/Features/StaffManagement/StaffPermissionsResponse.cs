namespace SystemTourTravel.Modules.Auth.Application.Features.StaffManagement;

public sealed record StaffPermissionsResponse(
    Guid StaffId,
    IReadOnlyCollection<int> DirectPermissionIds,
    IReadOnlyCollection<string> DirectPermissions,
    IReadOnlyCollection<string> EffectivePermissions,
    int Version = 0);
