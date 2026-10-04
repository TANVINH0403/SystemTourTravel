using SystemTourTravel.Modules.Auth.Application.Abstractions.AccessControl;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Authentication;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Persistence;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Accounts;
using SystemTourTravel.Modules.Auth.Application.Features.AccountManagement.GetAccount;
using SystemTourTravel.Modules.Auth.Application.Common.Auth;
using SystemTourTravel.Modules.Auth.Domain.Accounts;

namespace SystemTourTravel.Modules.Auth.Application.Features.AccountManagement.UpdateAccountStatus
{
    public sealed class UpdateAccountStatusCommandHandler(
     ICurrentAccountContext currentAccountContext,
     IAccountRepository accountRepository,
     IAccountRoleRepository accountRoleRepository,
     IAccountPermissionRepository accountPermissionRepository,
     IRefreshTokenRepository refreshTokenRepository,
     IUnitOfWork unitOfWork)
     : IRequestHandler<UpdateAccountStatusCommand, Result<AccountResponse>>
    {
        public async Task<Result<AccountResponse>> Handle(
            UpdateAccountStatusCommand command,
            CancellationToken cancellationToken)
        {
            if (!currentAccountContext.IsInRole(AuthRoleCodes.Admin))
            {
                return Result<AccountResponse>.Failure(
                    "OnlyAdminCanManageAccounts",
                    "Only admin accounts can update account status through this endpoint.");
            }

            if (currentAccountContext.AccountId == command.AccountId)
            {
                return Result<AccountResponse>.Failure(
                    "CannotManageSelf",
                    "Admin accounts cannot change their own status.");
            }

            var account = await accountRepository.GetByIdAsync(command.AccountId, cancellationToken);

            if (account is null)
            {
                return Result<AccountResponse>.Failure("AccountNotFound", "Account was not found.");
            }

            if (await accountRoleRepository.HasRoleAsync(account.Id, AuthRoleCodes.Admin, cancellationToken))
            {
                return Result<AccountResponse>.Failure(
                    "AdminAccountStatusProtected",
                    "Admin account status cannot be changed through this endpoint.");
            }

            if (account.Version != command.ExpectedVersion)
            {
                return Result<AccountResponse>.Failure("ConcurrencyConflict", "Account changed. Reload it before saving.");
            }

            var utcNow = DateTime.UtcNow;

            if (command.Status == AccountStatus.Locked)
            {
                account.Lock(utcNow);
                var activeTokens = await refreshTokenRepository.GetActiveByAccountIdAsync(account.Id, utcNow, cancellationToken);
                foreach (var token in activeTokens)
                {
                    token.Revoke(utcNow);
                }
            }
            else if (command.Status == AccountStatus.Active)
            {
                account.Unlock(utcNow);
            }
            else
            {
                return Result<AccountResponse>.Failure(
                    "UnsupportedAccountStatus",
                    "Status must be Active or Locked.");
            }

            await unitOfWork.SaveChangesAsync(cancellationToken);

            return Result<AccountResponse>.Success(
                await AccountResponseFactory.CreateAsync(
                    account,
                    accountRoleRepository,
                    accountPermissionRepository,
                    cancellationToken));
        }
    }
}
