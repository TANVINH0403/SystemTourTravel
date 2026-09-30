using MediatR;
using SystemTourTravel.BuildingBlocks.Results;
using SystemTourTravel.Modules.Auth.Application.Abstractions.AccessControl;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Authentication;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Persistence;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Users;
using SystemTourTravel.Modules.Auth.Application.Common.Auth;
using SystemTourTravel.Modules.Auth.Domain.Users;

namespace SystemTourTravel.Modules.Auth.Application.Features.StaffManagement.AssignStaffPermissions;

public sealed class AssignStaffPermissionsCommandHandler(
    ICurrentUserContext currentUserContext,
    IUserRepository userRepository,
    IUserRoleRepository userRoleRepository,
    IPermissionRepository permissionRepository,
    IUserPermissionRepository userPermissionRepository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<AssignStaffPermissionsCommand, Result<StaffPermissionsResponse>>
{
    public async Task<Result<StaffPermissionsResponse>> Handle(
        AssignStaffPermissionsCommand command,
        CancellationToken cancellationToken)
    {
        if (!currentUserContext.IsInRole(AuthRoleCodes.Admin)
            && !currentUserContext.IsInRole(AuthRoleCodes.Owner))
        {
            return Result<StaffPermissionsResponse>.Failure(
                "StaffManagementForbidden",
                "Only admin or owner accounts can manage staff permissions.");
        }

        var user = await userRepository.GetByIdAsync(command.StaffId, cancellationToken);

        if (user is null)
        {
            return Result<StaffPermissionsResponse>.Failure("StaffNotFound", "Staff account was not found.");
        }

        if (!await userRoleRepository.HasRoleAsync(user.Id, AuthRoleCodes.Staff, cancellationToken))
        {
            return Result<StaffPermissionsResponse>.Failure(
                "TargetUserIsNotStaff",
                "Permissions can only be assigned directly to staff accounts.");
        }

        var permissionIds = command.PermissionIds
            .Where(permissionId => permissionId > 0)
            .Distinct()
            .ToArray();
        var permissions = await permissionRepository.GetByIdsAsync(permissionIds, cancellationToken);

        if (permissions.Count != permissionIds.Length)
        {
            return Result<StaffPermissionsResponse>.Failure("PermissionNotFound", "One or more permissions were not found.");
        }

        var forbiddenPermissionCode = permissions
            .Select(permission => permission.Code)
            .FirstOrDefault(code => !StaffPermissionRules.IsAssignable(code));

        if (forbiddenPermissionCode is not null)
        {
            return Result<StaffPermissionsResponse>.Failure(
                "PermissionNotAssignableToStaff",
                $"Permission '{forbiddenPermissionCode}' cannot be assigned directly to staff accounts.");
        }

        var existingPermissions = await userPermissionRepository.GetByUserIdAsync(user.Id, cancellationToken);
        userPermissionRepository.RemoveRange(existingPermissions);
        var utcNow = DateTime.UtcNow;

        foreach (var permissionId in permissionIds)
        {
            userPermissionRepository.Add(UserPermission.Create(user.Id, permissionId, utcNow));
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);

        var rolePermissionCodes = await userRoleRepository.GetPermissionCodesByUserIdAsync(user.Id, cancellationToken);
        var directPermissionCodes = permissions.Select(permission => permission.Code).OrderBy(code => code).ToArray();

        return Result<StaffPermissionsResponse>.Success(new StaffPermissionsResponse(
            user.Id,
            permissionIds.OrderBy(permissionId => permissionId).ToArray(),
            directPermissionCodes,
            rolePermissionCodes.Concat(directPermissionCodes).Distinct().OrderBy(code => code).ToArray()));
    }
}
