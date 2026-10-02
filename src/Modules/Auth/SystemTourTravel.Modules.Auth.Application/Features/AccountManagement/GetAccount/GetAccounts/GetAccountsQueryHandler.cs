using MediatR;
using SystemTourTravel.BuildingBlocks.Results;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Accounts;

namespace SystemTourTravel.Modules.Auth.Application.Features.AccountManagement.GetAccount.GetAccounts
{
    public sealed class GetAccountsQueryHandler(IAccountReadService accountReadService)
    : IRequestHandler<GetAccountsQuery, Result<PagedAccountResponse>>
    {
        public async Task<Result<PagedAccountResponse>> Handle(
            GetAccountsQuery query,
            CancellationToken cancellationToken)
        {
            var response = await accountReadService.GetAccountsAsync(
                query.Search,
                query.RoleCode,
                query.Status,
                query.Page,
                query.PageSize,
                cancellationToken);

            return Result<PagedAccountResponse>.Success(response);
        }
    }
}
