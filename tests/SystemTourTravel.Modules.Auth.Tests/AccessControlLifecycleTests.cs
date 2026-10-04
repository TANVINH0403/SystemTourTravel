using SystemTourTravel.Modules.Auth.Application.Features.PermissionManagement.UpdatePermissionStatus;
using SystemTourTravel.Modules.Auth.Application.Features.RoleManagement.UpdateRoleStatus;
using SystemTourTravel.Modules.Auth.Domain.Accounts;
using Xunit;

namespace SystemTourTravel.Modules.Auth.Tests;

public sealed class AccessControlLifecycleTests
{
    [Fact]
    public void CustomRole_CanBeDeactivatedAndReactivated()
    {
        var role = Role.Create("TOUR_MANAGER", "Tour manager", null);

        role.Deactivate();

        Assert.False(role.IsActive);
        Assert.False(role.IsSystem);

        role.Activate();

        Assert.True(role.IsActive);
    }

    [Fact]
    public void CustomPermission_CanBeDeactivatedAndReactivated()
    {
        var permission = Permission.Create(
            "TOUR_APPROVE",
            "Approve tours",
            "TOUR",
            null);

        permission.Deactivate();

        Assert.False(permission.IsActive);
        Assert.False(permission.IsSystem);

        permission.Activate();

        Assert.True(permission.IsActive);
    }

    [Fact]
    public void UpdateRoleStatus_WithoutStatus_IsInvalid()
    {
        var command = new UpdateRoleStatusCommand(RoleId: 1, IsActive: null, ExpectedVersion: 0);

        var result = new UpdateRoleStatusCommandValidator().Validate(command);

        Assert.False(result.IsValid);
    }

    [Fact]
    public void UpdatePermissionStatus_WithoutStatus_IsInvalid()
    {
        var command = new UpdatePermissionStatusCommand(PermissionId: 1, IsActive: null, ExpectedVersion: 0);

        var result = new UpdatePermissionStatusCommandValidator().Validate(command);

        Assert.False(result.IsValid);
    }
}
