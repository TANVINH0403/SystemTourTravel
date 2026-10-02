using MediatR;
using SystemTourTravel.BuildingBlocks.Results;
using SystemTourTravel.Modules.Auth.Application.Abstractions.AccessControl;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Accounts;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Authentication;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Persistence;
using SystemTourTravel.Modules.Auth.Application.Common.Auth;
using SystemTourTravel.Modules.Auth.Application.Features.AccountManagement.GetAccount;

namespace SystemTourTravel.Modules.Auth.Application.Features.AccountManagement.RestoreAccount;

public sealed class RestoreAccountCommandHandler(
    ICurrentAccountContext currentAccountContext,
    IAccountRepository accountRepository,
    IAccountRoleRepository accountRoleRepository,
    IAccountPermissionRepository accountPermissionRepository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RestoreAccountCommand, Result<AccountResponse>>
{
    public async Task<Result<AccountResponse>> Handle(RestoreAccountCommand command, CancellationToken cancellationToken)
    {
        if (!currentAccountContext.IsInRole(AuthRoleCodes.Admin))
        {
            return Result<AccountResponse>.Failure("AccountRestoreForbidden", "Only admin accounts can restore accounts through this endpoint.");
        }

        var account = await accountRepository.GetByIdIncludingDeletedAsync(command.AccountId, cancellationToken);

        if (account is null)
        {
            return Result<AccountResponse>.Failure("AccountNotFound", "Account was not found.");
        }

        if (await accountRoleRepository.HasRoleAsync(account.Id, AuthRoleCodes.Admin, cancellationToken))
        {
            return Result<AccountResponse>.Failure("AdminAccountRestoreProtected", "Admin accounts cannot be restored through this endpoint.");
        }

        if (!account.IsDeleted)
        {
            return Result<AccountResponse>.Failure("AccountNotDeleted", "Account is not deleted.");
        }

        account.Restore(DateTime.UtcNow);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<AccountResponse>.Success(await AccountResponseFactory.CreateAsync(
            account,
            accountRoleRepository,
            accountPermissionRepository,
            cancellationToken));
    }
}
