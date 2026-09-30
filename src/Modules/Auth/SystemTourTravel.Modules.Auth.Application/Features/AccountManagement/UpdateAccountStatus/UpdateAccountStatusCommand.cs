using MediatR;
using SystemTourTravel.BuildingBlocks.Results;
using SystemTourTravel.Modules.Auth.Application.Features.AccountManagement.GetAccount;

namespace SystemTourTravel.Modules.Auth.Application.Features.AccountManagement.UpdateAccountStatus
{
    public sealed record UpdateAccountStatusCommand(Guid UserId, string Status) 
        : IRequest<Result<AccountResponse>>;
}
