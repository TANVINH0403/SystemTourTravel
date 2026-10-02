using MediatR;
using SystemTourTravel.BuildingBlocks.Results;
using SystemTourTravel.Modules.Auth.Application.Abstractions.AccessControl;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Accounts;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Authentication;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Persistence;
using SystemTourTravel.Modules.Auth.Application.Common.Auth;

namespace SystemTourTravel.Modules.Auth.Application.Features.StaffManagement.RestoreStaff;

public sealed class RestoreStaffCommandHandler(
    ICurrentAccountContext currentAccountContext,
    IAccountRepository accountRepository,
    IAccountRoleRepository accountRoleRepository,
    IStaffReadService staffReadService,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RestoreStaffCommand, Result<StaffResponse>>
{
    public async Task<Result<StaffResponse>> Handle(RestoreStaffCommand command, CancellationToken cancellationToken)
    {
        if (!currentAccountContext.IsInRole(AuthRoleCodes.Admin)
            && !currentAccountContext.IsInRole(AuthRoleCodes.Owner))
        {
            return Result<StaffResponse>.Failure("StaffRestoreForbidden", "Only admin or owner accounts can restore staff accounts.");
        }

        var account = await accountRepository.GetByIdIncludingDeletedAsync(command.StaffId, cancellationToken);

        if (account is null)
        {
            return Result<StaffResponse>.Failure("StaffNotFound", "Staff account was not found.");
        }

        if (!await accountRoleRepository.HasRoleAsync(account.Id, AuthRoleCodes.Staff, cancellationToken))
        {
            return Result<StaffResponse>.Failure("TargetAccountIsNotStaff", "Only staff accounts can be managed through this endpoint.");
        }

        if (await accountRoleRepository.HasRoleAsync(account.Id, AuthRoleCodes.Admin, cancellationToken))
        {
            return Result<StaffResponse>.Failure("AdminAccountRestoreProtected", "Admin accounts cannot be restored through this endpoint.");
        }

        if (!account.IsDeleted)
        {
            return Result<StaffResponse>.Failure("StaffNotDeleted", "Staff account is not deleted.");
        }

        account.Restore(DateTime.UtcNow);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        var response = await staffReadService.GetStaffByIdAsync(account.Id, cancellationToken);
        return response is null
            ? Result<StaffResponse>.Failure("StaffNotFound", "Staff account was not found.")
            : Result<StaffResponse>.Success(response);
    }
}
