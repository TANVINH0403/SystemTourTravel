using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SystemTourTravel.Modules.Auth.Application.Abstractions.AccessControl;
using SystemTourTravel.Modules.Auth.Application.Features.AccountManagement.GetAccount;
using SystemTourTravel.Modules.Auth.Domain.Accounts;

namespace SystemTourTravel.Modules.Auth.Application.Features.AccountManagement
{
    public static class AccountResponseFactory
    {
        public static async Task<AccountResponse> CreateAsync(
            Account account,
            IAccountRoleRepository accountRoleRepository,
            IAccountPermissionRepository accountPermissionRepository,
            CancellationToken cancellationToken)
        {
            var roleCodes = await accountRoleRepository.GetRoleCodesByAccountIdAsync(account.Id, cancellationToken);
            var rolePermissionCodes = await accountRoleRepository.GetPermissionCodesByAccountIdAsync(account.Id, cancellationToken);
            var directAccountPermissions = await accountPermissionRepository.GetByAccountIdAsync(account.Id, cancellationToken);
            var directPermissionCodes = await accountPermissionRepository.GetPermissionCodesByAccountIdAsync(account.Id, cancellationToken);
            var effectivePermissionCodes = rolePermissionCodes
                .Concat(directPermissionCodes)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(code => code)
                .ToArray();

            return new AccountResponse(
                account.Id,
                account.Email,
                account.EmailVerified,
                account.Status.ToString(),
                account.CreatedAt,
                account.UpdatedAt,
                roleCodes.OrderBy(code => code).ToArray(),
                directAccountPermissions.Select(permission => permission.PermissionId).OrderBy(permissionId => permissionId).ToArray(),
                directPermissionCodes.OrderBy(code => code).ToArray(),
                effectivePermissionCodes,
                account.Version);
        }
    }

}
