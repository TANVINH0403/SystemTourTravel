using SystemTourTravel.Modules.Auth.Application.Abstractions.AccessControl;
using SystemTourTravel.Modules.Auth.Application.Features.PermissionManagement;
using SystemTourTravel.Modules.Auth.Application.Features.PermissionManagement.GetPermission;
using Xunit;

namespace SystemTourTravel.Modules.Auth.Tests;

public sealed class PermissionReadModelTests
{
    [Fact]
    public async Task GetPermissions_ForwardsIncludeInactiveToReadService()
    {
        IReadOnlyCollection<PermissionResponse> expected =
        [
            new PermissionResponse(
                10,
                "TOUR_APPROVE",
                "Approve tours",
                "TOUR",
                null,
                false,
                false)
        ];
        var readService = new StubPermissionReadService(expected);
        var handler = new GetPermissionsQueryHandler(readService);

        var result = await handler.Handle(
            new GetPermissionsQuery(IncludeInactive: true),
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(expected, result.Value);
        Assert.True(readService.IncludeInactive);
    }

    private sealed class StubPermissionReadService(IReadOnlyCollection<PermissionResponse> responses)
        : IPermissionReadService
    {
        public bool IncludeInactive { get; private set; }

        public Task<IReadOnlyCollection<PermissionResponse>> GetPermissionsAsync(
            bool includeInactive,
            CancellationToken cancellationToken)
        {
            IncludeInactive = includeInactive;
            return Task.FromResult(responses);
        }
    }
}
