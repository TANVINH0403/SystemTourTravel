using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SystemTourTravel.BuildingBlocks.Results;
using SystemTourTravel.Modules.Auth.Application.Abstractions.AccessControl;
using SystemTourTravel.Modules.Auth.Domain.Users;

namespace SystemTourTravel.Modules.Auth.Application.Features.RoleManagement.GetRoles
{
    public sealed class GetRolesQueryHandler(
    IRoleRepository roleRepository,
    IPermissionRepository permissionRepository,
    IRolePermissionRepository rolePermissionRepository)
    : IRequestHandler<GetRolesQuery, Result<IReadOnlyCollection<RoleResponse>>>
    {
        public async Task<Result<IReadOnlyCollection<RoleResponse>>> Handle(
            GetRolesQuery request,
            CancellationToken cancellationToken)
        {
            var roles = await roleRepository.GetAllAsync(cancellationToken);
            var permissions = await permissionRepository.GetAllAsync(cancellationToken);
            var permissionsById = permissions.ToDictionary(permission => permission.Id);
            var responses = new List<RoleResponse>();

            foreach (var role in roles)
            {
                var rolePermissions = await rolePermissionRepository.GetByRoleIdAsync(role.Id, cancellationToken);
                var permissionCodes = rolePermissions
                    .Select(rolePermission => permissionsById.GetValueOrDefault(rolePermission.PermissionId)?.Code)
                    .Where(permissionCode => permissionCode is not null)
                    .Select(permissionCode => permissionCode!)
                    .OrderBy(permissionCode => permissionCode)
                    .ToArray();

                responses.Add(ToResponse(role, permissionCodes));
            }

            return Result<IReadOnlyCollection<RoleResponse>>.Success(responses);
        }

        private static RoleResponse ToResponse(Role role, IReadOnlyCollection<string> permissionCodes)
        {
            return new RoleResponse(role.Id, role.Code, role.RoleName, role.Description, permissionCodes);
        }
    }
}
