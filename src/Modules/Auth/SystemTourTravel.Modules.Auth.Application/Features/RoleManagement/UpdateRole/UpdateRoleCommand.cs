using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SystemTourTravel.BuildingBlocks.Results;

namespace SystemTourTravel.Modules.Auth.Application.Features.RoleManagement.UpdateRole
{
    public sealed record UpdateRoleCommand(
    int RoleId,
    string RoleName,
    string? Description) : IRequest<Result<RoleResponse>>;

}
