using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SystemTourTravel.Modules.Auth.Application.Features.RoleManagement.AssignRole
{
    public sealed record AssignRolePermissionsCommand(
    int RoleId,
    IReadOnlyCollection<int> PermissionIds,
    int? ExpectedVersion = null) : IRequest<Result<RoleResponse>>;

}
