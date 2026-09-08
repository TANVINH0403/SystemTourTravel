using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SystemTourTravel.BuildingBlocks.Results;
using SystemTourTravel.Modules.Auth.Domain.Users;

namespace SystemTourTravel.Modules.Auth.Application.Features.UserAccessManagement.GetUser.GetUserById
{
    //Lấy thông tin một user theo UserId
    public sealed record GetUserByIdQuery(Guid UserId) : IRequest<Result<AuthUserResponse>>;
}
