using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SystemTourTravel.BuildingBlocks.Results;
using SystemTourTravel.Modules.Auth.Application.Abstractions.AccessControl;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Users;

namespace SystemTourTravel.Modules.Auth.Application.Features.UserAccessManagement.GetUser.GetUserById
{
    public sealed class GetUserByIdQueryHandler(
    IUserRepository userRepository,
    IUserRoleRepository userRoleRepository,
    IUserPermissionRepository userPermissionRepository)
    : IRequestHandler<GetUserByIdQuery, Result<AuthUserResponse>>
    {
        public async Task<Result<AuthUserResponse>> Handle(
            GetUserByIdQuery query,
            CancellationToken cancellationToken)
        {
            var user = await userRepository.GetByIdAsync(query.UserId, cancellationToken);

            if (user is null)
            {
                return Result<AuthUserResponse>.Failure("UserNotFound", "User was not found.");
            }

            return Result<AuthUserResponse>.Success(
                await AuthUserResponseFactory.CreateAsync(
                    user,
                    userRoleRepository,
                    userPermissionRepository,
                    cancellationToken));
        }
    }
}
