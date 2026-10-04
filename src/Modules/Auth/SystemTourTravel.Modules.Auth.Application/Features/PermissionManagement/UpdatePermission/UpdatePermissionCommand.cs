using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SystemTourTravel.Modules.Auth.Application.Features.PermissionManagement.updatePermission
{

    public sealed record UpdatePermissionCommand(
        int PermissionId,
        string Name,
        string Group,
        string? Description,
        int? ExpectedVersion = null) : IRequest<Result<PermissionResponse>>;

}
