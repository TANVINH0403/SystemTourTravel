using Microsoft.AspNetCore.Authorization;

namespace SystemTourTravel.Modules.Auth.Infrastructure.Authorization;

public sealed class PermissionRequirement(string permissionCode) : IAuthorizationRequirement
{
    public string PermissionCode { get; } = permissionCode;
}
