using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SystemTourTravel.BuildingBlocks.Results;
using SystemTourTravel.Modules.Auth.Application.Abstractions.AccessControl;

namespace SystemTourTravel.Modules.Auth.Application.Features.RoleManagement.GetRoles
{
    public sealed class GetRolesQueryHandler(IRoleReadService roleReadService)
    : IRequestHandler<GetRolesQuery, Result<IReadOnlyCollection<RoleResponse>>>
    {
        public async Task<Result<IReadOnlyCollection<RoleResponse>>> Handle(
            GetRolesQuery request,
            CancellationToken cancellationToken)
        {
            var roles = await roleReadService.GetRolesAsync(request.IncludeInactive, cancellationToken);
            return Result<IReadOnlyCollection<RoleResponse>>.Success(roles);
        }
    }
}
