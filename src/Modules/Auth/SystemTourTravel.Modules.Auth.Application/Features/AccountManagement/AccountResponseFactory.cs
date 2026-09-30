using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SystemTourTravel.Modules.Auth.Application.Abstractions.AccessControl;
using SystemTourTravel.Modules.Auth.Application.Features.AccountManagement.GetAccount;
using SystemTourTravel.Modules.Auth.Domain.Users;

namespace SystemTourTravel.Modules.Auth.Application.Features.AccountManagement
{
    public static class AccountResponseFactory
    {
        public static async Task<AccountResponse> CreateAsync(
            User user,
            IUserRoleRepository userRoleRepository,
            IUserPermissionRepository userPermissionRepository,
            CancellationToken cancellationToken)
        {
            var roleCodes = await userRoleRepository.GetRoleCodesByUserIdAsync(user.Id, cancellationToken);
            var rolePermissionCodes = await userRoleRepository.GetPermissionCodesByUserIdAsync(user.Id, cancellationToken);
            var directUserPermissions = await userPermissionRepository.GetByUserIdAsync(user.Id, cancellationToken);
            var directPermissionCodes = await userPermissionRepository.GetPermissionCodesByUserIdAsync(user.Id, cancellationToken);
            var effectivePermissionCodes = rolePermissionCodes
                .Concat(directPermissionCodes)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(code => code)
                .ToArray();

            return new AccountResponse(
                user.Id,
                user.Email,
                user.EmailVerified,
                user.Status.ToString(),
                user.CreatedAt,
                user.UpdatedAt,
                roleCodes.OrderBy(code => code).ToArray(),
                directUserPermissions.Select(permission => permission.PermissionId).OrderBy(permissionId => permissionId).ToArray(),
                directPermissionCodes.OrderBy(code => code).ToArray(),
                effectivePermissionCodes);
        }
    }

}
