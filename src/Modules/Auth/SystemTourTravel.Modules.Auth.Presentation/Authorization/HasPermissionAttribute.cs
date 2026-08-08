using Microsoft.AspNetCore.Authorization;

namespace SystemTourTravel.Modules.Auth.Presentation.Authorization;

public sealed class HasPermissionAttribute : AuthorizeAttribute
{
    public HasPermissionAttribute(string permissionCode)
    {
        Policy = $"Permission:{permissionCode}";
    }
}
