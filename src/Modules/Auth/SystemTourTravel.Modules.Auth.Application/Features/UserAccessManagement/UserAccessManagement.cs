using FluentValidation;
using MediatR;
using SystemTourTravel.BuildingBlocks.Results;
using SystemTourTravel.Modules.Auth.Application.Abstractions.AccessControl;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Authentication;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Persistence;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Users;
using SystemTourTravel.Modules.Auth.Application.Common.Auth;
using SystemTourTravel.Modules.Auth.Domain.Users;

namespace SystemTourTravel.Modules.Auth.Application.Features.UserAccessManagement;

public sealed record CreateStaffAccountCommand(
    string Email,
    string Password,
    string ConfirmPassword,
    IReadOnlyCollection<int> PermissionIds) : IRequest<Result<StaffAccountResponse>>;

public sealed record StaffAccountResponse(
    Guid UserId,
    string Email,
    IReadOnlyCollection<string> Roles,
    IReadOnlyCollection<int> DirectPermissionIds,
    IReadOnlyCollection<string> DirectPermissions,
    IReadOnlyCollection<string> EffectivePermissions);

public sealed class CreateStaffAccountCommandValidator : AbstractValidator<CreateStaffAccountCommand>
{
    public CreateStaffAccountCommandValidator()
    {
        RuleFor(command => command.Email)
            .NotEmpty()
            .MaximumLength(255)
            .EmailAddress()
            .Must(AuthEmailRules.IsStaffEmail)
            .WithMessage($"Staff email must use {AuthEmailRules.StaffDomain} domain.");

        RuleFor(command => command.Password)
            .NotEmpty()
            .MinimumLength(8)
            .MaximumLength(100);

        RuleFor(command => command.ConfirmPassword)
            .Equal(command => command.Password)
            .WithMessage("Confirm password must match password.");

        RuleFor(command => command.PermissionIds)
            .NotNull();
    }
}

public sealed class CreateStaffAccountCommandHandler(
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

        var adminOnlyPermissionCode = permissions
            .Select(permission => permission.Code)
            .FirstOrDefault(permissionCode => UserAccessRules.AdminOnlyPermissionCodes.Contains(permissionCode));

        if (adminOnlyPermissionCode is not null)
        {
            return Result<StaffAccountResponse>.Failure(
                "PermissionNotAssignableToStaff",
                $"Permission '{adminOnlyPermissionCode}' cannot be assigned directly to staff accounts.");
        }

        var utcNow = DateTime.UtcNow;
        var passwordHash = passwordHasher.Hash(command.Password);
        var user = User.RegisterWithPassword(email, passwordHash, phoneNumber: null, utcNow);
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

public sealed record AssignUserRolesCommand(
    Guid UserId,
    IReadOnlyCollection<int> RoleIds) : IRequest<Result<UserRolesResponse>>;

public sealed record UserRolesResponse(
    Guid UserId,
    IReadOnlyCollection<string> Roles);

public sealed class AssignUserRolesCommandValidator : AbstractValidator<AssignUserRolesCommand>
{
    public AssignUserRolesCommandValidator()
    {
        RuleFor(command => command.UserId)
            .NotEmpty();

        RuleFor(command => command.RoleIds)
            .NotNull();
    }
}

public sealed class AssignUserRolesCommandHandler(
    IUserRepository userRepository,
    IRoleRepository roleRepository,
    IUserRoleRepository userRoleRepository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<AssignUserRolesCommand, Result<UserRolesResponse>>
{
    public async Task<Result<UserRolesResponse>> Handle(
        AssignUserRolesCommand command,
        CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByIdAsync(command.UserId, cancellationToken);

        if (user is null)
        {
            return Result<UserRolesResponse>.Failure("UserNotFound", "User was not found.");
        }

        var roleIds = command.RoleIds
            .Where(roleId => roleId > 0)
            .Distinct()
            .ToArray();

        var roles = await roleRepository.GetByIdsAsync(roleIds, cancellationToken);

        if (roles.Count != roleIds.Length)
        {
            return Result<UserRolesResponse>.Failure("RoleNotFound", "One or more roles were not found.");
        }

        if (roles.Any(role => role.Code == AuthRoleCodes.Admin))
        {
            return Result<UserRolesResponse>.Failure(
                "AdminRoleNotAssignable",
                "Admin role can only be assigned by seed data.");
        }

        var existingUserRoles = await userRoleRepository.GetByUserIdAsync(user.Id, cancellationToken);
        userRoleRepository.RemoveRange(existingUserRoles);

        var utcNow = DateTime.UtcNow;

        foreach (var roleId in roleIds)
        {
            userRoleRepository.Add(UserRole.Create(user.Id, roleId, utcNow));
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<UserRolesResponse>.Success(new UserRolesResponse(
            user.Id,
            roles.Select(role => role.Code).OrderBy(code => code).ToArray()));
    }
}

public sealed record UserPermissionsResponse(
    Guid UserId,
    IReadOnlyCollection<int> DirectPermissionIds,
    IReadOnlyCollection<string> DirectPermissions,
    IReadOnlyCollection<string> EffectivePermissions);

public sealed record GetUserPermissionsQuery(Guid UserId) : IRequest<Result<UserPermissionsResponse>>;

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

public sealed record AssignUserPermissionsCommand(
    Guid UserId,
    IReadOnlyCollection<int> PermissionIds) : IRequest<Result<UserPermissionsResponse>>;

public sealed class AssignUserPermissionsCommandValidator : AbstractValidator<AssignUserPermissionsCommand>
{
    public AssignUserPermissionsCommandValidator()
    {
        RuleFor(command => command.UserId)
            .NotEmpty();

        RuleFor(command => command.PermissionIds)
            .NotNull();
    }
}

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

internal static class UserAccessRules
{
    public static readonly string[] AdminOnlyPermissionCodes =
    [
        AuthPermissionCodes.ManageRoles,
        AuthPermissionCodes.ManageUsers
    ];
}
