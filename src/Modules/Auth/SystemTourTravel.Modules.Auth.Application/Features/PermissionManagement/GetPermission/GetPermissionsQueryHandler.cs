using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SystemTourTravel.BuildingBlocks.Results;
using SystemTourTravel.Modules.Auth.Application.Abstractions.AccessControl;
using SystemTourTravel.Modules.Auth.Domain.Users;

namespace SystemTourTravel.Modules.Auth.Application.Features.PermissionManagement.GetPermission
{
    public sealed class GetPermissionsQueryHandler(IPermissionRepository permissionRepository)
    : IRequestHandler<GetPermissionsQuery, Result<IReadOnlyCollection<PermissionResponse>>>
    {
        public async Task<Result<IReadOnlyCollection<PermissionResponse>>> Handle(
            GetPermissionsQuery request,
            CancellationToken cancellationToken)
        {
            var permissions = await permissionRepository.GetAllAsync(cancellationToken);

            return Result<IReadOnlyCollection<PermissionResponse>>.Success(
                permissions.Select(ToResponse).ToArray());
        }

        private static PermissionResponse ToResponse(Permission permission)
        {
            return new PermissionResponse(
                permission.Id,
                permission.Code,
                permission.Name,
                permission.Group,
                permission.Description);
        }
    }
}
