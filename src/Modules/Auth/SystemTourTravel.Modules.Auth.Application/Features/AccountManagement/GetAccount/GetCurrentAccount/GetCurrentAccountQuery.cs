using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SystemTourTravel.BuildingBlocks.Results;

namespace SystemTourTravel.Modules.Auth.Application.Features.AccountManagement.GetAccount.GetCurrentAccount
{
    //Lấy thông tin account hiện tại
    public sealed record GetCurrentAccountQuery(Guid AccountId) : IRequest<Result<AccountResponse>>;
}
