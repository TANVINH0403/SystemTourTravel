using SystemTourTravel.Modules.Auth.Application.Features.AccountManagement.GetAccount;

namespace SystemTourTravel.Modules.Auth.Application.Abstractions.Accounts;

public interface IAccountDetailsReadService
{
    Task<AccountResponse?> GetByIdAsync(
        Guid accountId,
        CancellationToken cancellationToken);
}
