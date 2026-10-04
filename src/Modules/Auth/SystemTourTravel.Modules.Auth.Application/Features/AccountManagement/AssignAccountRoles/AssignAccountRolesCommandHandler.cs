using SystemTourTravel.Modules.Auth.Application.Abstractions.AccessControl;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Authentication;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Persistence;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Accounts;
using SystemTourTravel.Modules.Auth.Application.Common.Auth;
using SystemTourTravel.Modules.Auth.Domain.Accounts;

namespace SystemTourTravel.Modules.Auth.Application.Features.AccountManagement.AssignAccountRoles;

public sealed class AssignAccountRolesCommandHandler(
    ICurrentAccountContext currentAccountContext,
    IAccountRepository accountRepository,
    IRoleRepository roleRepository,
    IAccountRoleRepository accountRoleRepository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<AssignAccountRolesCommand, Result<AccountRolesResponse>>
{
    public async Task<Result<AccountRolesResponse>> Handle(
        AssignAccountRolesCommand command,
        CancellationToken cancellationToken)
    {
        if (!currentAccountContext.IsInRole(AuthRoleCodes.Admin))
        {
            return Result<AccountRolesResponse>.Failure(
                "OnlyAdminCanAssignRoles",
                "Only admin accounts can assign roles.");
        }

        var account = await accountRepository.GetByIdAsync(command.AccountId, cancellationToken);

        if (account is null)
        {
            return Result<AccountRolesResponse>.Failure("AccountNotFound", "Account was not found.");
        }

        var currentRoleCodes = await accountRoleRepository.GetRoleCodesByAccountIdAsync(account.Id, cancellationToken);

        if (currentRoleCodes.Contains(AuthRoleCodes.Admin, StringComparer.OrdinalIgnoreCase)
            || currentRoleCodes.Contains(AuthRoleCodes.Owner, StringComparer.OrdinalIgnoreCase))
        {
            return Result<AccountRolesResponse>.Failure(
                "ProtectedAccountRolesCannotBeChanged",
                "Admin and owner roles cannot be changed through the general role endpoint.");
        }

        if (account.Version != command.ExpectedVersion)
        {
            return Result<AccountRolesResponse>.Failure("ConcurrencyConflict", "Account changed. Reload it before saving.");
        }

        var roleIds = command.RoleIds
            .Where(roleId => roleId > 0)
            .Distinct()
            .ToArray();

        var roles = await roleRepository.GetByIdsAsync(roleIds, cancellationToken);

        if (roles.Count != roleIds.Length)
        {
            return Result<AccountRolesResponse>.Failure("RoleNotFound", "One or more roles were not found.");
        }

        if (roles.Any(role => !role.IsActive))
        {
            return Result<AccountRolesResponse>.Failure(
                "RoleInactive",
                "Inactive roles cannot be assigned to an account.");
        }

        var protectedRoleCode = roles
            .Select(role => role.Code)
            .FirstOrDefault(roleCode => roleCode is AuthRoleCodes.Admin or AuthRoleCodes.Owner);

        if (protectedRoleCode is not null)
        {
            return Result<AccountRolesResponse>.Failure(
                "ProtectedRoleNotAssignable",
                $"Role '{protectedRoleCode}' cannot be assigned through the general role endpoint.");
        }

        var existingAccountRoles = await accountRoleRepository.GetByAccountIdAsync(account.Id, cancellationToken);
        accountRoleRepository.RemoveRange(existingAccountRoles);

        var utcNow = DateTime.UtcNow;

        foreach (var roleId in roleIds)
        {
            accountRoleRepository.Add(AccountRole.Create(account.Id, roleId, utcNow));
        }

        account.AdvanceVersion();
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<AccountRolesResponse>.Success(new AccountRolesResponse(
            account.Id,
            roles.Select(role => role.Code).OrderBy(code => code).ToArray(),
            account.Version));
    }
}
