using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SystemTourTravel.Modules.Auth.Application.Features.RoleManagement.CreateRole
{
    public sealed record CreateRoleCommand(
    string Code,
    string RoleName,
    string? Description) : IRequest<Result<RoleResponse>>;

}
