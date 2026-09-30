using MediatR;
using SystemTourTravel.BuildingBlocks.Results;
using SystemTourTravel.Modules.Auth.Application.Abstractions.AccessControl;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Authentication;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Persistence;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Users;
using SystemTourTravel.Modules.Auth.Application.Features.AccountManagement.GetAccount;
using SystemTourTravel.Modules.Auth.Application.Common.Auth;
using SystemTourTravel.Modules.Auth.Domain.Users;

namespace SystemTourTravel.Modules.Auth.Application.Features.AccountManagement.UpdateAccountStatus
{
    public sealed class UpdateAccountStatusCommandHandler(
     ICurrentUserContext currentUserContext,
     IUserRepository userRepository,
     IUserRoleRepository userRoleRepository,
     IUserPermissionRepository userPermissionRepository,
     IUnitOfWork unitOfWork)
     : IRequestHandler<UpdateAccountStatusCommand, Result<AccountResponse>>
    {
        public async Task<Result<AccountResponse>> Handle(
            UpdateAccountStatusCommand command,
            CancellationToken cancellationToken)
        {
            if (!currentUserContext.IsInRole(AuthRoleCodes.Admin))
            {
                return Result<AccountResponse>.Failure(
                    "OnlyAdminCanManageUsers",
                    "Only admin accounts can update user status through this endpoint.");
            }

            if (currentUserContext.UserId == command.UserId)
            {
                return Result<AccountResponse>.Failure(
                    "CannotManageSelf",
                    "Admin accounts cannot change their own status.");
            }

            var user = await userRepository.GetByIdAsync(command.UserId, cancellationToken);

            if (user is null)
            {
                return Result<AccountResponse>.Failure("UserNotFound", "User was not found.");
            }

            if (await userRoleRepository.HasRoleAsync(user.Id, AuthRoleCodes.Admin, cancellationToken))
            {
                return Result<AccountResponse>.Failure(
                    "AdminAccountStatusProtected",
                    "Admin account status cannot be changed through this endpoint.");
            }

            var utcNow = DateTime.UtcNow;

            if (string.Equals(command.Status, nameof(UserStatus.Locked), StringComparison.OrdinalIgnoreCase))
            {
                user.Lock(utcNow);
            }
            else
            {
                user.Unlock(utcNow);
            }

            await unitOfWork.SaveChangesAsync(cancellationToken);

            return Result<AccountResponse>.Success(
                await AccountResponseFactory.CreateAsync(
                    user,
                    userRoleRepository,
                    userPermissionRepository,
                    cancellationToken));
        }
    }
}
