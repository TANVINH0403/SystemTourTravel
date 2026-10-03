using SystemTourTravel.Modules.Auth.Application.Features.AccountManagement.GetAccount.GetAccounts;
using SystemTourTravel.Modules.Auth.Domain.Accounts;

namespace SystemTourTravel.Modules.Auth.Application.Abstractions.Accounts;

public interface IAccountReadService
{
    Task<PagedAccountResponse> GetAccountsAsync(
        string? search,
        string? roleCode,
        AccountStatus? status,
        int page,
        int pageSize,
        CancellationToken cancellationToken);
}
