using SystemTourTravel.Modules.Auth.Application.Abstractions.AccessControl;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Authentication;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Persistence;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Accounts;
using SystemTourTravel.Modules.Auth.Application.Common.Auth;
using SystemTourTravel.Modules.Auth.Domain.Accounts;

namespace SystemTourTravel.Modules.Auth.Application.Features.StaffManagement.AssignStaffPermissions;

public sealed class AssignStaffPermissionsCommandHandler(
    ICurrentAccountContext currentAccountContext,
    IAccountRepository accountRepository,
    IAccountRoleRepository accountRoleRepository,
    IPermissionRepository permissionRepository,
    IAccountPermissionRepository accountPermissionRepository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<AssignStaffPermissionsCommand, Result<StaffPermissionsResponse>>
{
    public async Task<Result<StaffPermissionsResponse>> Handle(
        AssignStaffPermissionsCommand command,
        CancellationToken cancellationToken)
    {
        if (!currentAccountContext.IsInRole(AuthRoleCodes.Admin)
            && !currentAccountContext.IsInRole(AuthRoleCodes.Owner))
        {
            return Result<StaffPermissionsResponse>.Failure(
                "StaffManagementForbidden",
                "Only admin or owner accounts can manage staff permissions.");
        }

        var account = await accountRepository.GetByIdAsync(command.StaffId, cancellationToken);

        if (account is null)
        {
            return Result<StaffPermissionsResponse>.Failure("StaffNotFound", "Staff account was not found.");
        }

        if (!await accountRoleRepository.HasRoleAsync(account.Id, AuthRoleCodes.Staff, cancellationToken))
        {
            return Result<StaffPermissionsResponse>.Failure(
                "TargetAccountIsNotStaff",
                "Permissions can only be assigned directly to staff accounts.");
        }

        if (account.Version != command.ExpectedVersion)
        {
            return Result<StaffPermissionsResponse>.Failure("ConcurrencyConflict", "Staff account changed. Reload it before saving.");
        }

        var permissionIds = command.PermissionIds
            .Where(permissionId => permissionId > 0)
            .Distinct()
            .ToArray();
        var permissions = await permissionRepository.GetByIdsAsync(permissionIds, cancellationToken);

        if (permissions.Count != permissionIds.Length)
        {
            return Result<StaffPermissionsResponse>.Failure("PermissionNotFound", "One or more permissions were not found.");
        }

        if (permissions.Any(permission => !permission.IsActive))
        {
            return Result<StaffPermissionsResponse>.Failure(
                "PermissionInactive",
                "Inactive permissions cannot be assigned directly to a staff account.");
        }

        var forbiddenPermissionCode = permissions
            .Select(permission => permission.Code)
            .FirstOrDefault(code => !StaffPermissionRules.IsAssignable(code));

        if (forbiddenPermissionCode is not null)
        {
            return Result<StaffPermissionsResponse>.Failure(
                "PermissionNotAssignableToStaff",
                $"Permission '{forbiddenPermissionCode}' cannot be assigned directly to staff accounts.");
        }

        var existingPermissions = await accountPermissionRepository.GetByAccountIdAsync(account.Id, cancellationToken);
        accountPermissionRepository.RemoveRange(existingPermissions);
        var utcNow = DateTime.UtcNow;

        foreach (var permissionId in permissionIds)
        {
            accountPermissionRepository.Add(AccountPermission.Create(account.Id, permissionId, utcNow));
        }

        account.AdvanceVersion();
        await unitOfWork.SaveChangesAsync(cancellationToken);

        var rolePermissionCodes = await accountRoleRepository.GetPermissionCodesByAccountIdAsync(account.Id, cancellationToken);
        var directPermissionCodes = permissions.Select(permission => permission.Code).OrderBy(code => code).ToArray();

        return Result<StaffPermissionsResponse>.Success(new StaffPermissionsResponse(
            account.Id,
            permissionIds.OrderBy(permissionId => permissionId).ToArray(),
            directPermissionCodes,
            rolePermissionCodes.Concat(directPermissionCodes).Distinct().OrderBy(code => code).ToArray(),
            account.Version));
    }
}
