using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SystemTourTravel.BuildingBlocks.Results;
using SystemTourTravel.Modules.Auth.Domain.Accounts;

namespace SystemTourTravel.Modules.Auth.Application.Features.AccountManagement.GetAccount.GetAccountById
{
    //Lấy thông tin một account theo AccountId
    public sealed record GetAccountByIdQuery(Guid AccountId) : IRequest<Result<AccountResponse>>;
}
