using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SystemTourTravel.Modules.Auth.Application.Features.UserAccessManagement.GetUser
{
    public sealed record AuthUserResponse(
    Guid UserId,
    string Email,
    bool EmailVerified,
    string Status,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    IReadOnlyCollection<string> Roles,
    IReadOnlyCollection<int> DirectPermissionIds,
    IReadOnlyCollection<string> DirectPermissions,
    IReadOnlyCollection<string> EffectivePermissions);
}
