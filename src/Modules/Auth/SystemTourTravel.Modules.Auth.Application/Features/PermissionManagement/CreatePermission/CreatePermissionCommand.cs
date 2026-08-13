using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SystemTourTravel.BuildingBlocks.Results;

namespace SystemTourTravel.Modules.Auth.Application.Features.PermissionManagement.CreatePermission
{
    public sealed record CreatePermissionCommand(
    string Code,
    string Name,
    string Group,
    string? Description) : IRequest<Result<PermissionResponse>>;

}
