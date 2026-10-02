using SystemTourTravel.Modules.Auth.Application.Abstractions.AccessControl;
using SystemTourTravel.Modules.Auth.Application.Features.RoleManagement;
using SystemTourTravel.Modules.Auth.Application.Features.RoleManagement.GetRoles;
using Xunit;

namespace SystemTourTravel.Modules.Auth.Tests;

public sealed class RoleReadModelTests
{
    [Fact]
    public async Task GetRoles_ReturnsResponsesFromReadService()
    {
        IReadOnlyCollection<RoleResponse> expected =
        [
            new RoleResponse(
                2,
                "STAFF",
                "Nhan vien",
                "Tai khoan nhan vien",
                true,
                true,
                ["TOUR_READ"])
        ];
        var readService = new StubRoleReadService(expected);
        var handler = new GetRolesQueryHandler(readService);

        var result = await handler.Handle(new GetRolesQuery(IncludeInactive: true), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(expected, result.Value);
        Assert.True(readService.IncludeInactive);
    }

    private sealed class StubRoleReadService(IReadOnlyCollection<RoleResponse> responses)
        : IRoleReadService
    {
        public bool IncludeInactive { get; private set; }

        public Task<IReadOnlyCollection<RoleResponse>> GetRolesAsync(
            bool includeInactive,
            CancellationToken cancellationToken)
        {
            IncludeInactive = includeInactive;
            return Task.FromResult(responses);
        }
    }
}
