using SystemTourTravel.Modules.Auth.Application.Abstractions.Accounts;
using SystemTourTravel.Modules.Auth.Application.Features.AccountManagement.GetAccount;
using SystemTourTravel.Modules.Auth.Application.Features.AccountManagement.GetAccount.GetAccountById;
using SystemTourTravel.Modules.Auth.Application.Features.AccountManagement.GetAccount.GetCurrentAccount;
using Xunit;

namespace SystemTourTravel.Modules.Auth.Tests;

public sealed class AccountDetailsReadModelTests
{
    [Fact]
    public async Task GetAccountById_ReturnsResponseFromReadService()
    {
        var accountId = Guid.NewGuid();
        var expected = CreateResponse(accountId);
        var handler = new GetAccountByIdQueryHandler(new StubAccountDetailsReadService(expected));

        var result = await handler.Handle(new GetAccountByIdQuery(accountId), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(expected, result.Value);
    }

    [Fact]
    public async Task GetAccountById_WhenReadServiceReturnsNull_ReturnsNotFound()
    {
        var handler = new GetAccountByIdQueryHandler(new StubAccountDetailsReadService(null));

        var result = await handler.Handle(new GetAccountByIdQuery(Guid.NewGuid()), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal("AccountNotFound", result.Error?.Code);
    }

    [Fact]
    public async Task GetCurrentAccount_ReturnsResponseFromReadService()
    {
        var accountId = Guid.NewGuid();
        var expected = CreateResponse(accountId);
        var handler = new GetCurrentAccountQueryHandler(new StubAccountDetailsReadService(expected));

        var result = await handler.Handle(new GetCurrentAccountQuery(accountId), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(expected, result.Value);
    }

    private static AccountResponse CreateResponse(Guid accountId)
    {
        return new AccountResponse(
            accountId,
            "account@tourtravel.test",
            true,
            "Active",
            DateTime.UtcNow,
            null,
            ["STAFF"],
            [1001],
            ["TOUR_READ"],
            ["TOUR_READ"]);
    }

    private sealed class StubAccountDetailsReadService(AccountResponse? response)
        : IAccountDetailsReadService
    {
        public Task<AccountResponse?> GetByIdAsync(
            Guid accountId,
            CancellationToken cancellationToken)
        {
            return Task.FromResult(response);
        }
    }
}
