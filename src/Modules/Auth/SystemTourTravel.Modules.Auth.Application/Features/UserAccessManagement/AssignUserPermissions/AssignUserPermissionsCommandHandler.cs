using MediatR;
using SystemTourTravel.BuildingBlocks.Results;
using SystemTourTravel.Modules.Auth.Application.Abstractions.AccessControl;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Persistence;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Users;
using SystemTourTravel.Modules.Auth.Application.Common.Auth;
using SystemTourTravel.Modules.Auth.Domain.Users;

namespace SystemTourTravel.Modules.Auth.Application.Features.UserAccessManagement.AssignUserPermissions;

public sealed class AssignUserPermissionsCommandHandler(
    IUserRepository userRepository,
    IUserRoleRepository userRoleRepository,
    IPermissionRepository permissionRepository,
    IUserPermissionRepository userPermissionRepository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<AssignUserPermissionsCommand, Result<UserPermissionsResponse>>
{
    public async Task<Result<UserPermissionsResponse>> Handle(
        AssignUserPermissionsCommand command,
        CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByIdAsync(command.UserId, cancellationToken);

        if (user is null)
        {
            return Result<UserPermissionsResponse>.Failure("UserNotFound", "User was not found.");
        }

        var roleCodes = await userRoleRepository.GetRoleCodesByUserIdAsync(user.Id, cancellationToken);

        if (!roleCodes.Contains(AuthRoleCodes.Staff))
        {
            return Result<UserPermissionsResponse>.Failure("TargetUserIsNotStaff", "Permissions can only be assigned directly to staff accounts.");
        }

        var permissionIds = command.PermissionIds
            .Where(permissionId => permissionId > 0)
            .Distinct()
            .ToArray();

        var permissions = await permissionRepository.GetByIdsAsync(permissionIds, cancellationToken);

        if (permissions.Count != permissionIds.Length)
        {
            return Result<UserPermissionsResponse>.Failure("PermissionNotFound", "One or more permissions were not found.");
        }

        var adminOnlyPermissionCode = permissions
            .Select(permission => permission.Code)
            .FirstOrDefault(permissionCode => UserAccessRules.AdminOnlyPermissionCodes.Contains(permissionCode));

        if (adminOnlyPermissionCode is not null)
        {
            return Result<UserPermissionsResponse>.Failure(
                "PermissionNotAssignableToStaff",
                $"Permission '{adminOnlyPermissionCode}' cannot be assigned directly to staff accounts.");
        }

        var existingUserPermissions = await userPermissionRepository.GetByUserIdAsync(user.Id, cancellationToken);
        userPermissionRepository.RemoveRange(existingUserPermissions);

        var utcNow = DateTime.UtcNow;

        foreach (var permissionId in permissionIds)
        {
            userPermissionRepository.Add(UserPermission.Create(user.Id, permissionId, utcNow));
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);

        var rolePermissionCodes = await userRoleRepository.GetPermissionCodesByUserIdAsync(user.Id, cancellationToken);
        var directPermissionCodes = permissions.Select(permission => permission.Code).OrderBy(code => code).ToArray();

        return Result<UserPermissionsResponse>.Success(new UserPermissionsResponse(
            user.Id,
            permissionIds.OrderBy(permissionId => permissionId).ToArray(),
            directPermissionCodes,
            rolePermissionCodes.Concat(directPermissionCodes).Distinct().OrderBy(code => code).ToArray()));
    }
}
