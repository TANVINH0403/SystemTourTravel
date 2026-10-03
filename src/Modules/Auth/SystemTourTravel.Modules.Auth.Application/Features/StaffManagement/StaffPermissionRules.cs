using SystemTourTravel.Modules.Auth.Application.Common.Auth;

namespace SystemTourTravel.Modules.Auth.Application.Features.StaffManagement;

internal static class StaffPermissionRules
{
    private static readonly HashSet<string> AssignablePermissionCodes = new(StringComparer.OrdinalIgnoreCase)
    {
        AuthPermissionCodes.ReadDashboard,
        AuthPermissionCodes.ReadTours,
        AuthPermissionCodes.ManageTours,
        AuthPermissionCodes.ReadBookings,
        AuthPermissionCodes.ManageBookings,
        AuthPermissionCodes.ReadCustomers,
        AuthPermissionCodes.ManageCustomers,
        AuthPermissionCodes.ReadPayments,
        AuthPermissionCodes.ManagePayments,
        AuthPermissionCodes.ReadRefunds,
        AuthPermissionCodes.ManageRefunds,
        AuthPermissionCodes.ReadPromotions,
        AuthPermissionCodes.ManagePromotions
    };

    public static bool IsAssignable(string permissionCode)
    {
        return AssignablePermissionCodes.Contains(permissionCode);
    }

    public static IReadOnlyCollection<string> GetAssignablePermissionCodes()
    {
        return AssignablePermissionCodes.ToArray();
    }
}
