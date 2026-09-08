using MediatR;
using SystemTourTravel.BuildingBlocks.Results;
using SystemTourTravel.Modules.Auth.Application.Abstractions.AccessControl;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Users;
using SystemTourTravel.Modules.Auth.Application.Common.Auth;
using SystemTourTravel.Modules.Auth.Application.Features.UserAccessManagement.AssignUserPermissions;

namespace SystemTourTravel.Modules.Auth.Application.Features.UserAccessManagement.GetUserPermissions;

public sealed class GetUserPermissionsQueryHandler(
    IUserRepository userRepository,
    IUserRoleRepository userRoleRepository,
    IUserPermissionRepository userPermissionRepository)
    : IRequestHandler<GetUserPermissionsQuery, Result<UserPermissionsResponse>>
{
    public async Task<Result<UserPermissionsResponse>> Handle(
        GetUserPermissionsQuery query,
        CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByIdAsync(query.UserId, cancellationToken);

        if (user is null)
        {
            return Result<UserPermissionsResponse>.Failure("UserNotFound", "User was not found.");
        }

        var roleCodes = await userRoleRepository.GetRoleCodesByUserIdAsync(user.Id, cancellationToken);

        if (!roleCodes.Contains(AuthRoleCodes.Staff))
        {
            return Result<UserPermissionsResponse>.Failure("TargetUserIsNotStaff", "Permissions can only be assigned directly to staff accounts.");
        }

        var directUserPermissions = await userPermissionRepository.GetByUserIdAsync(user.Id, cancellationToken);
        var permissionCodes = await userPermissionRepository.GetPermissionCodesByUserIdAsync(user.Id, cancellationToken);
        var rolePermissionCodes = await userRoleRepository.GetPermissionCodesByUserIdAsync(user.Id, cancellationToken);

        return Result<UserPermissionsResponse>.Success(new UserPermissionsResponse(
            user.Id,
            directUserPermissions.Select(userPermission => userPermission.PermissionId).OrderBy(permissionId => permissionId).ToArray(),
            permissionCodes.OrderBy(code => code).ToArray(),
            rolePermissionCodes.Concat(permissionCodes).Distinct().OrderBy(code => code).ToArray()));
    }
}
