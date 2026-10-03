using MediatR;
using SystemTourTravel.BuildingBlocks.Results;
using SystemTourTravel.Modules.Auth.Application.Abstractions.AccessControl;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Accounts;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Authentication;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Otp;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Persistence;
using SystemTourTravel.Modules.Auth.Application.Common.Auth;

namespace SystemTourTravel.Modules.Auth.Application.Features.StaffManagement.SoftDeleteStaff;

public sealed class SoftDeleteStaffCommandHandler(
    ICurrentAccountContext currentAccountContext,
    IAccountRepository accountRepository,
    IAccountRoleRepository accountRoleRepository,
    IRefreshTokenRepository refreshTokenRepository,
    IAccountOtpRepository accountOtpRepository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SoftDeleteStaffCommand, Result>
{
    public async Task<Result> Handle(SoftDeleteStaffCommand command, CancellationToken cancellationToken)
    {
        if (!currentAccountContext.IsInRole(AuthRoleCodes.Admin)
            && !currentAccountContext.IsInRole(AuthRoleCodes.Owner))
        {
            return Result.Failure("StaffDeletionForbidden", "Only admin or owner accounts can delete staff accounts.");
        }

        if (currentAccountContext.AccountId is not Guid actorAccountId)
        {
            return Result.Failure("CurrentAccountUnavailable", "Current account could not be identified.");
        }

        if (actorAccountId == command.StaffId)
        {
            return Result.Failure("CannotDeleteSelf", "Accounts cannot delete themselves.");
        }

        var account = await accountRepository.GetByIdIncludingDeletedAsync(command.StaffId, cancellationToken);

        if (account is null)
        {
            return Result.Failure("StaffNotFound", "Staff account was not found.");
        }

        if (!await accountRoleRepository.HasRoleAsync(account.Id, AuthRoleCodes.Staff, cancellationToken))
        {
            return Result.Failure("TargetAccountIsNotStaff", "Only staff accounts can be managed through this endpoint.");
        }

        if (await accountRoleRepository.HasRoleAsync(account.Id, AuthRoleCodes.Admin, cancellationToken))
        {
            return Result.Failure("AdminAccountDeletionProtected", "Admin accounts cannot be deleted through this endpoint.");
        }

        if (account.IsDeleted)
        {
            return Result.Failure("StaffAlreadyDeleted", "Staff account is already deleted.");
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
