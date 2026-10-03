using MediatR;
using SystemTourTravel.BuildingBlocks.Results;
using SystemTourTravel.Modules.Auth.Application.Features.AccountManagement.GetAccount;
using SystemTourTravel.Modules.Auth.Domain.Accounts;

namespace SystemTourTravel.Modules.Auth.Application.Features.AccountManagement.UpdateAccountStatus
{
    public sealed record UpdateAccountStatusCommand(Guid AccountId, AccountStatus Status)
        : IRequest<Result<AccountResponse>>;
}
