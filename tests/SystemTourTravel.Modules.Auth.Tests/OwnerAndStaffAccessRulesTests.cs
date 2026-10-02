using SystemTourTravel.Modules.Auth.Application.Common.Auth;
using SystemTourTravel.Modules.Auth.Application.Features.StaffManagement;
using Xunit;

namespace SystemTourTravel.Modules.Auth.Tests;

public sealed class OwnerAndStaffAccessRulesTests
{
    [Fact]
    public void OwnerEmail_IsAllowedForAuthentication()
    {
        Assert.True(AuthEmailRules.IsOwnerEmail("owner@owner.tourtravel"));
        Assert.True(AuthEmailRules.IsAllowedLoginEmail("owner@owner.tourtravel"));
    }

    [Theory]
    [InlineData(AuthPermissionCodes.ManageRoles)]
    [InlineData(AuthPermissionCodes.ReadAccounts)]
    [InlineData(AuthPermissionCodes.ManageAccounts)]
    public void AuthPermissions_CannotBeAssignedDirectlyToStaff(string permissionCode)
    {
        Assert.False(StaffPermissionRules.IsAssignable(permissionCode));
    }

    [Fact]
    public void UnknownPermission_IsNotAssignableToStaffByDefault()
    {
        Assert.False(StaffPermissionRules.IsAssignable("SYSTEM_UNKNOWN"));
    }

    [Theory]
    [InlineData(AuthPermissionCodes.ReadTours)]
    [InlineData(AuthPermissionCodes.ManageBookings)]
    [InlineData(AuthPermissionCodes.ReadPayments)]
    public void OperationalPermissions_CanBeAssignedDirectlyToStaff(string permissionCode)
    {
        Assert.True(StaffPermissionRules.IsAssignable(permissionCode));
    }
}
