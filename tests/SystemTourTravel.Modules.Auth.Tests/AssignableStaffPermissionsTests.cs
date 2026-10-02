using SystemTourTravel.Modules.Auth.Application.Abstractions.AccessControl;
using SystemTourTravel.Modules.Auth.Application.Common.Auth;
using SystemTourTravel.Modules.Auth.Application.Features.StaffManagement;
using SystemTourTravel.Modules.Auth.Application.Features.StaffManagement.GetAssignableStaffPermissions;
using Xunit;

namespace SystemTourTravel.Modules.Auth.Tests;

public sealed class AssignableStaffPermissionsTests
{
    [Fact]
    public async Task Handler_ReturnsOnlyPermissionsAllowedByStaffRules()
    {
        var expected = new AssignableStaffPermissionResponse(
            10,
            AuthPermissionCodes.ManageTours,
            "Manage tours",
            "TOUR",
            "Allows tour management");
        var readService = new StubAssignableStaffPermissionReadService([expected]);
        var handler = new GetAssignableStaffPermissionsQueryHandler(readService);

        var result = await handler.Handle(
            new GetAssignableStaffPermissionsQuery(),
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal([expected], result.Value);
        Assert.NotNull(readService.RequestedPermissionCodes);
        Assert.All(readService.RequestedPermissionCodes, code => Assert.True(StaffPermissionRules.IsAssignable(code)));
        Assert.DoesNotContain(AuthPermissionCodes.ManageRoles, readService.RequestedPermissionCodes);
        Assert.DoesNotContain(AuthPermissionCodes.ReadAccounts, readService.RequestedPermissionCodes);
        Assert.DoesNotContain(AuthPermissionCodes.ManageAccounts, readService.RequestedPermissionCodes);
    }

    private sealed class StubAssignableStaffPermissionReadService(
        IReadOnlyCollection<AssignableStaffPermissionResponse> responses)
        : IAssignableStaffPermissionReadService
    {
        public IReadOnlyCollection<string>? RequestedPermissionCodes { get; private set; }

        public Task<IReadOnlyCollection<AssignableStaffPermissionResponse>> GetAsync(
            IReadOnlyCollection<string> permissionCodes,
            CancellationToken cancellationToken)
        {
            RequestedPermissionCodes = permissionCodes;
            return Task.FromResult(responses);
        }
    }
}
