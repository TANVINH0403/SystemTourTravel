using MediatR;
using SystemTourTravel.BuildingBlocks.Results;
using SystemTourTravel.Modules.Auth.Application.Abstractions.AccessControl;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Authentication;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Persistence;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Users;
using SystemTourTravel.Modules.Auth.Application.Common.Auth;
using SystemTourTravel.Modules.Auth.Domain.Users;

namespace SystemTourTravel.Modules.Auth.Application.Features.AccountManagement.CreateOwnerAccount;

public sealed class CreateOwnerAccountCommandHandler(
    ICurrentUserContext currentUserContext,
    IUserRepository userRepository,
    IRoleRepository roleRepository,
    IUserRoleRepository userRoleRepository,
    IUnitOfWork unitOfWork,
    IPasswordHasher passwordHasher)
    : IRequestHandler<CreateOwnerAccountCommand, Result<OwnerAccountResponse>>
{
    public async Task<Result<OwnerAccountResponse>> Handle(
        CreateOwnerAccountCommand command,
        CancellationToken cancellationToken)
    {
        if (!currentUserContext.IsInRole(AuthRoleCodes.Admin))
        {
            return Result<OwnerAccountResponse>.Failure(
                "OnlyAdminCanCreateOwner",
                "Only admin accounts can create owner accounts.");
        }

        var email = command.Email.Trim().ToLowerInvariant();

        if (await userRepository.ExistsByEmailAsync(email, cancellationToken))
        {
            return Result<OwnerAccountResponse>.Failure("EmailAlreadyExists", "Email already exists.");
        }

        var ownerRole = await roleRepository.GetByCodeAsync(AuthRoleCodes.Owner, cancellationToken);

        if (ownerRole is null)
        {
            return Result<OwnerAccountResponse>.Failure("OwnerRoleMissing", "Owner role is not configured.");
        }

        var utcNow = DateTime.UtcNow;
        var user = User.RegisterWithPassword(email, passwordHasher.Hash(command.Password), phoneNumber: null, utcNow);
        user.ConfirmEmail(utcNow);

        userRepository.Add(user);
        userRoleRepository.Add(UserRole.Create(user.Id, ownerRole.Id, utcNow));
        await unitOfWork.SaveChangesAsync(cancellationToken);

        var permissionCodes = await userRoleRepository.GetPermissionCodesByUserIdAsync(user.Id, cancellationToken);

        return Result<OwnerAccountResponse>.Success(new OwnerAccountResponse(
            user.Id,
            user.Email,
            [ownerRole.Code],
            permissionCodes.OrderBy(code => code).ToArray()));
    }
}
