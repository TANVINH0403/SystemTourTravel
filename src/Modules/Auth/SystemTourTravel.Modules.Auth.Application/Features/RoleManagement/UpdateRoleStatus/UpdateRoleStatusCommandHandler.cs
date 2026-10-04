using SystemTourTravel.Modules.Auth.Application.Abstractions.AccessControl;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Persistence;

namespace SystemTourTravel.Modules.Auth.Application.Features.RoleManagement.UpdateRoleStatus;

public sealed class UpdateRoleStatusCommandHandler(
    IRoleRepository roleRepository,
    IRolePermissionRepository rolePermissionRepository,
    IPermissionRepository permissionRepository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateRoleStatusCommand, Result<RoleResponse>>
{
    public async Task<Result<RoleResponse>> Handle(
        UpdateRoleStatusCommand command,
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

        if (command.IsActive is not bool isActive)
        {
            return Result<RoleResponse>.Failure("RoleStatusRequired", "Role status is required.");
        }

        if (!isActive && role.IsSystem)
        {
            return Result<RoleResponse>.Failure(
                "SystemRoleStatusProtected",
                "System roles cannot be deactivated.");
        }

        if (isActive)
        {
            role.Activate();
        }
        else
        {
            role.Deactivate();
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);

        var rolePermissions = await rolePermissionRepository.GetByRoleIdAsync(role.Id, cancellationToken);
        var permissions = await permissionRepository.GetByIdsAsync(
            rolePermissions.Select(rolePermission => rolePermission.PermissionId).ToArray(),
            cancellationToken);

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
