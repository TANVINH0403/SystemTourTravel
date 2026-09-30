using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SystemTourTravel.BuildingBlocks.Results;

namespace SystemTourTravel.Modules.Auth.Application.Features.RoleManagement.AssignRole
{
    public sealed record AssignRolePermissionsCommand(
    int RoleId,
    IReadOnlyCollection<int> PermissionIds) : IRequest<Result<RoleResponse>>;

}
