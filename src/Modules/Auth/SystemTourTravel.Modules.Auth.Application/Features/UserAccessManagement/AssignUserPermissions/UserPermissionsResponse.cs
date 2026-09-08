namespace SystemTourTravel.Modules.Auth.Application.Features.UserAccessManagement.AssignUserPermissions;

public sealed record UserPermissionsResponse(
    Guid UserId,
    IReadOnlyCollection<int> DirectPermissionIds,
    IReadOnlyCollection<string> DirectPermissions,
    IReadOnlyCollection<string> EffectivePermissions);
