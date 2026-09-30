using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SystemTourTravel.BuildingBlocks.Results;
using SystemTourTravel.Modules.Auth.Domain.Users;

namespace SystemTourTravel.Modules.Auth.Application.Features.AccountManagement.GetAccount.GetAccounts
{

    //Lấy danh sách user, có filter/search
    public sealed record GetAccountsQuery(
        string? Search,
        string? RoleCode,
        UserStatus? Status) : IRequest<Result<IReadOnlyCollection<AccountResponse>>>;
}
