using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SystemTourTravel.Modules.Auth.Application.Features.PermissionManagement
{
    public sealed record PermissionResponse(
        int Id,
        string Code,
        string Name,
        string Group,
        string? Description,
        bool IsActive,
    bool IsSystem,
    int Version = 0);

}
