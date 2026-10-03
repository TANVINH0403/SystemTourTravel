using MediatR;
using SystemTourTravel.BuildingBlocks.Results;
using SystemTourTravel.Modules.Auth.Domain.Accounts;

namespace SystemTourTravel.Modules.Auth.Application.Features.AccountManagement.GetAccount.GetAccounts
{

    //Lấy danh sách account, có filter/search
    public sealed record GetAccountsQuery(
        string? Search,
        string? RoleCode,
        AccountStatus? Status,
        int Page,
        int PageSize) : IRequest<Result<PagedAccountResponse>>;
}
