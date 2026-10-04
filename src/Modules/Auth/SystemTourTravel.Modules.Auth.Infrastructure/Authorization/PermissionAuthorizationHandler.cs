using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;
using SystemTourTravel.Modules.Auth.Application.Abstractions.AccessControl;

namespace SystemTourTravel.Modules.Auth.Infrastructure.Authorization;

public sealed class PermissionAuthorizationHandler(
    IAccountRoleRepository accountRoleRepository,
    IAccountPermissionRepository accountPermissionRepository)
    : AuthorizationHandler<PermissionRequirement>
{
    protected override async Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        PermissionRequirement requirement)
    {
        var hasPermission = context.User.Claims.Any(
            claim =>
                claim.Type == "permission"
                && string.Equals(claim.Value, requirement.PermissionCode, StringComparison.OrdinalIgnoreCase));

        var accountIdValue = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!hasPermission || !Guid.TryParse(accountIdValue, out var accountId))
        {
            return;
        }

        var cancellationToken = context.Resource is HttpContext httpContext
            ? httpContext.RequestAborted
            : CancellationToken.None;
        var rolePermissions = await accountRoleRepository.GetPermissionCodesByAccountIdAsync(
            accountId, cancellationToken);
        if (rolePermissions.Contains(requirement.PermissionCode, StringComparer.OrdinalIgnoreCase))
        {
            context.Succeed(requirement);
            return;
        }

        var directPermissions = await accountPermissionRepository.GetPermissionCodesByAccountIdAsync(
            accountId, cancellationToken);
        if (directPermissions.Contains(requirement.PermissionCode, StringComparer.OrdinalIgnoreCase))
        {
            context.Succeed(requirement);
        }
    }
}
