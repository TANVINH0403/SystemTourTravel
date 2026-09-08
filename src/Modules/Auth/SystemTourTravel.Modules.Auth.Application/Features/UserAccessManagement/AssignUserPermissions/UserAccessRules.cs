using SystemTourTravel.Modules.Auth.Application.Common.Auth;

namespace SystemTourTravel.Modules.Auth.Application.Features.UserAccessManagement.AssignUserPermissions;

internal static class UserAccessRules
{
    public static readonly string[] AdminOnlyPermissionCodes =
    [
        AuthPermissionCodes.ManageRoles,
        AuthPermissionCodes.ManageUsers
    ];
}
