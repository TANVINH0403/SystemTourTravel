using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SystemTourTravel.Modules.Auth.Application.Features.RoleManagement.UpdateRole
{
    public sealed record UpdateRoleCommand(
    int RoleId,
    string RoleName,
    string? Description,
    int? ExpectedVersion = null) : IRequest<Result<RoleResponse>>;

}
