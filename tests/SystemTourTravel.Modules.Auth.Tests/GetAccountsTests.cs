using SystemTourTravel.Modules.Auth.Application.Abstractions.Accounts;
using SystemTourTravel.Modules.Auth.Application.Features.AccountManagement.GetAccount.GetAccounts;
using SystemTourTravel.Modules.Auth.Domain.Accounts;
using Xunit;

namespace SystemTourTravel.Modules.Auth.Tests;

public sealed class GetAccountsTests
{
    [Fact]
    public async Task Handler_ReturnsPagedResultFromReadService()
    {
        var account = new AccountListItemResponse(
            Guid.NewGuid(),
            "staff@tourtravel.test",
            true,
            AccountStatus.Active.ToString(),
            DateTime.UtcNow,
            null,
            ["STAFF"]);
        var expected = new PagedAccountResponse(2, 20, 25, [account]);
        var readService = new StubAccountReadService(expected);
        var handler = new GetAccountsQueryHandler(readService);
        var query = new GetAccountsQuery("staff", "STAFF", AccountStatus.Active, 2, 20);

        var result = await handler.Handle(query, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(expected, result.Value);
        Assert.Equal(query, readService.Query);
    }

    private sealed class StubAccountReadService(PagedAccountResponse response) : IAccountReadService
    {
        public GetAccountsQuery? Query { get; private set; }

        public Task<PagedAccountResponse> GetAccountsAsync(
            string? search,
            string? roleCode,
            AccountStatus? status,
            int page,
            int pageSize,
            CancellationToken cancellationToken)
        {
            Query = new GetAccountsQuery(search, roleCode, status, page, pageSize);
            return Task.FromResult(response);
        }
    }
}
