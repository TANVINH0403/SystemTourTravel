using SystemTourTravel.Modules.Auth.Application.Abstractions.AccessControl;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Authentication;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Persistence;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Accounts;
using SystemTourTravel.Modules.Auth.Application.Common.Auth;
using SystemTourTravel.Modules.Auth.Domain.Accounts;

namespace SystemTourTravel.Modules.Auth.Application.Features.StaffManagement.UpdateStaffStatus;

public sealed class UpdateStaffStatusCommandHandler(
    ICurrentAccountContext currentAccountContext,
    IAccountRepository accountRepository,
    IAccountRoleRepository accountRoleRepository,
    IStaffReadService staffReadService,
    IRefreshTokenRepository refreshTokenRepository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateStaffStatusCommand, Result<StaffResponse>>
{
    public async Task<Result<StaffResponse>> Handle(
        UpdateStaffStatusCommand command,
        CancellationToken cancellationToken)
    {
        if (!currentAccountContext.IsInRole(AuthRoleCodes.Admin)
            && !currentAccountContext.IsInRole(AuthRoleCodes.Owner))
        {
            return Result<StaffResponse>.Failure(
                "StaffManagementForbidden",
                "Only admin or owner accounts can update staff status.");
        }

        var account = await accountRepository.GetByIdAsync(command.StaffId, cancellationToken);

        if (account is null)
        {
            return Result<StaffResponse>.Failure("StaffNotFound", "Staff account was not found.");
        }

        if (!await accountRoleRepository.HasRoleAsync(account.Id, AuthRoleCodes.Staff, cancellationToken))
        {
            return Result<StaffResponse>.Failure(
                "TargetAccountIsNotStaff",
                "Only staff accounts can be managed through this endpoint.");
        }

        if (account.Version != command.ExpectedVersion)
        {
            return Result<StaffResponse>.Failure("ConcurrencyConflict", "Staff account changed. Reload it before saving.");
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
            return Result<StaffResponse>.Failure(
                "UnsupportedAccountStatus",
                "Status must be Active or Locked.");
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);

        var response = await staffReadService.GetStaffByIdAsync(account.Id, cancellationToken);
        return response is null
            ? Result<StaffResponse>.Failure("StaffNotFound", "Staff account was not found.")
            : Result<StaffResponse>.Success(response);
    }
}
