using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SystemTourTravel.Modules.Auth.Application.Abstractions.AccessControl;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Persistence;
using SystemTourTravel.Modules.Auth.Domain.Accounts;

namespace SystemTourTravel.Modules.Auth.Application.Features.RoleManagement.AssignRole
{
    public sealed class AssignRolePermissionsCommandHandler(
    IRoleRepository roleRepository,
    IPermissionRepository permissionRepository,
    IRolePermissionRepository rolePermissionRepository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<AssignRolePermissionsCommand, Result<RoleResponse>>
    {
        public async Task<Result<RoleResponse>> Handle(
            AssignRolePermissionsCommand command,
            CancellationToken cancellationToken)
        {
            var role = await roleRepository.GetByIdAsync(command.RoleId, cancellationToken);

            if (role is null)
            {
                return Result<RoleResponse>.Failure("RoleNotFound", "Role was not found.");
            }

            if (role.Version != command.ExpectedVersion)
            {
                return Result<RoleResponse>.Failure("ConcurrencyConflict", "Role changed. Reload it before saving.");
            }

            var permissionIds = command.PermissionIds
                .Where(permissionId => permissionId > 0)
                .Distinct()
                .ToArray();

            var permissions = await permissionRepository.GetByIdsAsync(permissionIds, cancellationToken);

            if (permissions.Count != permissionIds.Length)
            {
                return Result<RoleResponse>.Failure("PermissionNotFound", "One or more permissions were not found.");
            }

            if (permissions.Any(permission => !permission.IsActive))
            {
                return Result<RoleResponse>.Failure(
                    "PermissionInactive",
                    "Inactive permissions cannot be assigned to a role.");
            }

            var existingRolePermissions = await rolePermissionRepository.GetByRoleIdAsync(role.Id, cancellationToken);
            rolePermissionRepository.RemoveRange(existingRolePermissions);

            var utcNow = DateTime.UtcNow;

            foreach (var permissionId in permissionIds)
            {
                rolePermissionRepository.Add(RolePermission.Create(role.Id, permissionId, utcNow));
            }

            role.AdvanceVersion();
            await unitOfWork.SaveChangesAsync(cancellationToken);

            return Result<RoleResponse>.Success(new RoleResponse(
                role.Id,
                role.Code,
                role.RoleName,
                role.Description,
                role.IsActive,
                role.IsSystem,
                permissions.Select(permission => permission.Code).OrderBy(code => code).ToArray(),
                role.Version));
        }
    }

}
