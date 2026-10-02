using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SystemTourTravel.BuildingBlocks.Results;
using SystemTourTravel.Modules.Auth.Application.Abstractions.AccessControl;

namespace SystemTourTravel.Modules.Auth.Application.Features.PermissionManagement.GetPermission
{
    public sealed class GetPermissionsQueryHandler(IPermissionReadService permissionReadService)
    : IRequestHandler<GetPermissionsQuery, Result<IReadOnlyCollection<PermissionResponse>>>
    {
        public async Task<Result<IReadOnlyCollection<PermissionResponse>>> Handle(
            GetPermissionsQuery request,
            CancellationToken cancellationToken)
        {
            var permissions = await permissionReadService.GetPermissionsAsync(
                request.IncludeInactive,
                cancellationToken);
            return Result<IReadOnlyCollection<PermissionResponse>>.Success(permissions);
        }
    }
}
