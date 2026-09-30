using MediatR;
using SystemTourTravel.BuildingBlocks.Results;
using SystemTourTravel.Modules.Auth.Application.Abstractions.AccessControl;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Authentication;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Persistence;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Users;
using SystemTourTravel.Modules.Auth.Application.Common.Auth;
using SystemTourTravel.Modules.Auth.Domain.Users;

namespace SystemTourTravel.Modules.Auth.Application.Features.StaffManagement.CreateStaffAccount;

public sealed class CreateStaffAccountCommandHandler(
    ICurrentUserContext currentUserContext,
    IUserRepository userRepository,
    IRoleRepository roleRepository,
    IPermissionRepository permissionRepository,
    IUserRoleRepository userRoleRepository,
    IUserPermissionRepository userPermissionRepository,
    IUnitOfWork unitOfWork,
    IPasswordHasher passwordHasher)
    : IRequestHandler<CreateStaffAccountCommand, Result<StaffAccountResponse>>
{
    public async Task<Result<StaffAccountResponse>> Handle(
        CreateStaffAccountCommand command,
        CancellationToken cancellationToken)
    {
        if (!currentUserContext.IsInRole(AuthRoleCodes.Admin)
            && !currentUserContext.IsInRole(AuthRoleCodes.Owner))
        {
            return Result<StaffAccountResponse>.Failure(
                "StaffManagementForbidden",
                "Only admin or owner accounts can create staff accounts.");
        }

        var email = command.Email.Trim().ToLowerInvariant();

        if (await userRepository.ExistsByEmailAsync(email, cancellationToken))
        {
            return Result<StaffAccountResponse>.Failure("EmailAlreadyExists", "Email already exists.");
        }

        var staffRole = await roleRepository.GetByCodeAsync(AuthRoleCodes.Staff, cancellationToken);

        if (staffRole is null)
        {
            return Result<StaffAccountResponse>.Failure("StaffRoleMissing", "Staff role is not configured.");
        }

        var permissionIds = command.PermissionIds
            .Where(permissionId => permissionId > 0)
            .Distinct()
            .ToArray();
        var permissions = await permissionRepository.GetByIdsAsync(permissionIds, cancellationToken);

        if (permissions.Count != permissionIds.Length)
        {
            return Result<StaffAccountResponse>.Failure("PermissionNotFound", "One or more permissions were not found.");
        }

        var forbiddenPermissionCode = permissions
            .Select(permission => permission.Code)
            .FirstOrDefault(code => !StaffPermissionRules.IsAssignable(code));

        if (forbiddenPermissionCode is not null)
        {
            return Result<StaffAccountResponse>.Failure(
                "PermissionNotAssignableToStaff",
                $"Permission '{forbiddenPermissionCode}' cannot be assigned directly to staff accounts.");
        }

        var utcNow = DateTime.UtcNow;
        var user = User.RegisterWithPassword(email, passwordHasher.Hash(command.Password), phoneNumber: null, utcNow);
        user.ConfirmEmail(utcNow);

        userRepository.Add(user);
        userRoleRepository.Add(UserRole.Create(user.Id, staffRole.Id, utcNow));

        foreach (var permissionId in permissionIds)
        {
            userPermissionRepository.Add(UserPermission.Create(user.Id, permissionId, utcNow));
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);

        var rolePermissionCodes = await userRoleRepository.GetPermissionCodesByUserIdAsync(user.Id, cancellationToken);
        var directPermissionCodes = permissions.Select(permission => permission.Code).OrderBy(code => code).ToArray();

        return Result<StaffAccountResponse>.Success(new StaffAccountResponse(
            user.Id,
            user.Email,
            [staffRole.Code],
            permissionIds.OrderBy(permissionId => permissionId).ToArray(),
            directPermissionCodes,
            rolePermissionCodes.Concat(directPermissionCodes).Distinct().OrderBy(code => code).ToArray()));
    }
}
