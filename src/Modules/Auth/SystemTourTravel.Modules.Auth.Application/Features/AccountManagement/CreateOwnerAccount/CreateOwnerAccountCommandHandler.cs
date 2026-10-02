using MediatR;
using SystemTourTravel.BuildingBlocks.Results;
using SystemTourTravel.Modules.Auth.Application.Abstractions.AccessControl;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Authentication;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Persistence;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Accounts;
using SystemTourTravel.Modules.Auth.Application.Common.Auth;
using SystemTourTravel.Modules.Auth.Domain.Accounts;

namespace SystemTourTravel.Modules.Auth.Application.Features.AccountManagement.CreateOwnerAccount;

public sealed class CreateOwnerAccountCommandHandler(
    ICurrentAccountContext currentAccountContext,
    IAccountRepository accountRepository,
    IRoleRepository roleRepository,
    IAccountRoleRepository accountRoleRepository,
    IUnitOfWork unitOfWork,
    IPasswordHasher passwordHasher)
    : IRequestHandler<CreateOwnerAccountCommand, Result<OwnerAccountResponse>>
{
    public async Task<Result<OwnerAccountResponse>> Handle(
        CreateOwnerAccountCommand command,
        CancellationToken cancellationToken)
    {
        if (!currentAccountContext.IsInRole(AuthRoleCodes.Admin))
        {
            return Result<OwnerAccountResponse>.Failure(
                "OnlyAdminCanCreateOwner",
                "Only admin accounts can create owner accounts.");
        }

        var email = command.Email.Trim().ToLowerInvariant();

        if (await accountRepository.ExistsByEmailAsync(email, cancellationToken))
        {
            return Result<OwnerAccountResponse>.Failure("EmailAlreadyExists", "Email already exists.");
        }

        var ownerRole = await roleRepository.GetByCodeAsync(AuthRoleCodes.Owner, cancellationToken);

        if (ownerRole is null || !ownerRole.IsActive)
        {
            return Result<OwnerAccountResponse>.Failure("OwnerRoleMissing", "Owner role is not configured.");
        }

        var utcNow = DateTime.UtcNow;
        var account = Account.RegisterWithPassword(email, passwordHasher.Hash(command.Password), phoneNumber: null, utcNow);
        account.ConfirmEmail(utcNow);

        accountRepository.Add(account);
        accountRoleRepository.Add(AccountRole.Create(account.Id, ownerRole.Id, utcNow));
        await unitOfWork.SaveChangesAsync(cancellationToken);

        var permissionCodes = await accountRoleRepository.GetPermissionCodesByAccountIdAsync(account.Id, cancellationToken);

        return Result<OwnerAccountResponse>.Success(new OwnerAccountResponse(
            account.Id,
            account.Email,
            [ownerRole.Code],
            permissionCodes.OrderBy(code => code).ToArray()));
    }
}
