using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SystemTourTravel.BuildingBlocks.Results;
using SystemTourTravel.Modules.Auth.Application.Abstractions.AccessControl;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Users;

namespace SystemTourTravel.Modules.Auth.Application.Features.AccountManagement.GetAccount.GetCurrentAccount
{
    public sealed class GetCurrentAccountQueryHandler(
    IUserRepository userRepository,
    IUserRoleRepository userRoleRepository,
    IUserPermissionRepository userPermissionRepository)
    : IRequestHandler<GetCurrentAccountQuery, Result<AccountResponse>>
    {
        public async Task<Result<AccountResponse>> Handle(
            GetCurrentAccountQuery query,
            CancellationToken cancellationToken)
        {
            var user = await userRepository.GetByIdAsync(query.UserId, cancellationToken);

            if (user is null)
            {
                return Result<AccountResponse>.Failure("UserNotFound", "User was not found.");
            }

            return Result<AccountResponse>.Success(
                await AccountResponseFactory.CreateAsync(
                    user,
                    userRoleRepository,
                    userPermissionRepository,
                    cancellationToken));
        }
    }

}
