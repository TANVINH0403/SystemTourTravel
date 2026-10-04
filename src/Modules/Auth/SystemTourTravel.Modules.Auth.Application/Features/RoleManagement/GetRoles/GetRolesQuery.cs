using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SystemTourTravel.Modules.Auth.Application.Features.RoleManagement.GetRoles
{
    public sealed record GetRolesQuery(bool IncludeInactive)
        : IRequest<Result<IReadOnlyCollection<RoleResponse>>>;
}
