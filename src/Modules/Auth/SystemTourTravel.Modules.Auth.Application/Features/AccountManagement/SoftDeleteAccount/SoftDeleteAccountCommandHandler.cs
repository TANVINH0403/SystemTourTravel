using MediatR;
using SystemTourTravel.BuildingBlocks.Results;
using SystemTourTravel.Modules.Auth.Application.Abstractions.AccessControl;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Accounts;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Authentication;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Otp;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Persistence;
using SystemTourTravel.Modules.Auth.Application.Common.Auth;

namespace SystemTourTravel.Modules.Auth.Application.Features.AccountManagement.SoftDeleteAccount;

public sealed class SoftDeleteAccountCommandHandler(
    ICurrentAccountContext currentAccountContext,
    IAccountRepository accountRepository,
    IAccountRoleRepository accountRoleRepository,
    IRefreshTokenRepository refreshTokenRepository,
    IAccountOtpRepository accountOtpRepository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SoftDeleteAccountCommand, Result>
{
    public async Task<Result> Handle(SoftDeleteAccountCommand command, CancellationToken cancellationToken)
    {
        if (!currentAccountContext.IsInRole(AuthRoleCodes.Admin))
        {
            return Result.Failure("AccountDeletionForbidden", "Only admin accounts can delete accounts through this endpoint.");
        }

        if (currentAccountContext.AccountId is not Guid actorAccountId)
        {
            return Result.Failure("CurrentAccountUnavailable", "Current account could not be identified.");
        }

        if (actorAccountId == command.AccountId)
        {
            return Result.Failure("CannotDeleteSelf", "Admin accounts cannot delete themselves.");
        }

        var account = await accountRepository.GetByIdIncludingDeletedAsync(command.AccountId, cancellationToken);

        if (account is null)
        {
            return Result.Failure("AccountNotFound", "Account was not found.");
        }

        if (account.IsDeleted)
        {
            return Result.Failure("AccountAlreadyDeleted", "Account is already deleted.");
        }

        if (await accountRoleRepository.HasRoleAsync(account.Id, AuthRoleCodes.Admin, cancellationToken))
        {
            return Result.Failure("AdminAccountDeletionProtected", "Admin accounts cannot be deleted through this endpoint.");
        }

        var utcNow = DateTime.UtcNow;
        account.SoftDelete(actorAccountId, command.Reason, utcNow);

        var activeRefreshTokens = await refreshTokenRepository.GetActiveByAccountIdAsync(account.Id, utcNow, cancellationToken);
        foreach (var refreshToken in activeRefreshTokens)
        {
            refreshToken.Revoke(utcNow);
        }

        await accountOtpRepository.RevokeAllAsync(account.Id, account.Email, utcNow, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
