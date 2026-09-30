using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SystemTourTravel.BuildingBlocks.Results;
using SystemTourTravel.Modules.Auth.Domain.Users;

namespace SystemTourTravel.Modules.Auth.Application.Features.AccountManagement.GetAccount.GetAccountById
{
    //Lấy thông tin một user theo UserId
    public sealed record GetAccountByIdQuery(Guid UserId) : IRequest<Result<AccountResponse>>;
}
