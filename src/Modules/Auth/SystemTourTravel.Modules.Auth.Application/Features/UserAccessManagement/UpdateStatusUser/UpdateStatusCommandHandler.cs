using MediatR;
using SystemTourTravel.BuildingBlocks.Results;
using SystemTourTravel.Modules.Auth.Application.Abstractions.AccessControl;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Persistence;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Users;
using SystemTourTravel.Modules.Auth.Application.Features.UserAccessManagement.GetUser;
using SystemTourTravel.Modules.Auth.Domain.Users;

namespace SystemTourTravel.Modules.Auth.Application.Features.UserAccessManagement.UpdateStatusUser
{
    public sealed class UpdateStatusCommandHandler(
     IUserRepository userRepository,
     IUserRoleRepository userRoleRepository,
     IUserPermissionRepository userPermissionRepository,
     IUnitOfWork unitOfWork)
     : IRequestHandler<UpdateStatusCommand, Result<AuthUserResponse>>
    {
        public async Task<Result<AuthUserResponse>> Handle(
            UpdateStatusCommand command,
            CancellationToken cancellationToken)
        {
            var user = await userRepository.GetByIdAsync(command.UserId, cancellationToken);

            if (user is null)
            {
                return Result<AuthUserResponse>.Failure("UserNotFound", "User was not found.");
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

            return Result<AuthUserResponse>.Success(
                await AuthUserResponseFactory.CreateAsync(
                    user,
                    userRoleRepository,
                    userPermissionRepository,
                    cancellationToken));
        }
    }
}
