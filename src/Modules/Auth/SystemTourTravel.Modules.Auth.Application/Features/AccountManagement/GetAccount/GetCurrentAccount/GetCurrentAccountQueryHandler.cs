using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SystemTourTravel.BuildingBlocks.Results;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Accounts;

namespace SystemTourTravel.Modules.Auth.Application.Features.AccountManagement.GetAccount.GetCurrentAccount
{
    public sealed class GetCurrentAccountQueryHandler(IAccountDetailsReadService accountDetailsReadService)
    : IRequestHandler<GetCurrentAccountQuery, Result<AccountResponse>>
    {
        public async Task<Result<AccountResponse>> Handle(
            GetCurrentAccountQuery query,
            CancellationToken cancellationToken)
        {
            var account = await accountDetailsReadService.GetByIdAsync(query.AccountId, cancellationToken);

            if (account is null)
            {
                return Result<AccountResponse>.Failure("AccountNotFound", "Account was not found.");
            }

            return Result<AccountResponse>.Success(account);
        }
    }

}
