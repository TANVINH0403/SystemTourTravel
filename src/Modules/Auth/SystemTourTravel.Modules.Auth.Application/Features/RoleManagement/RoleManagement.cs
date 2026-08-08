using FluentValidation;
using MediatR;
using SystemTourTravel.BuildingBlocks.Results;
using SystemTourTravel.Modules.Auth.Application.Abstractions.AccessControl;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Persistence;
using SystemTourTravel.Modules.Auth.Domain.Users;

namespace SystemTourTravel.Modules.Auth.Application.Features.RoleManagement;

public sealed record RoleResponse(
    int Id,
    string Code,
    string RoleName,
    string? Description,
    IReadOnlyCollection<string> Permissions);

public sealed record GetRolesQuery : IRequest<Result<IReadOnlyCollection<RoleResponse>>>;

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

public sealed record CreateRoleCommand(
    string Code,
    string RoleName,
    string? Description) : IRequest<Result<RoleResponse>>;

public sealed class CreateRoleCommandValidator : AbstractValidator<CreateRoleCommand>
{
    public CreateRoleCommandValidator()
    {
        RuleFor(command => command.Code)
            .NotEmpty()
            .MaximumLength(50);

        RuleFor(command => command.RoleName)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(command => command.Description)
            .MaximumLength(255);
    }
}

public sealed class CreateRoleCommandHandler(
    IRoleRepository roleRepository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CreateRoleCommand, Result<RoleResponse>>
{
    public async Task<Result<RoleResponse>> Handle(
        CreateRoleCommand command,
        CancellationToken cancellationToken)
    {
        var code = command.Code.Trim().ToUpperInvariant();

        if (await roleRepository.ExistsByCodeAsync(code, excludedRoleId: null, cancellationToken))
        {
            return Result<RoleResponse>.Failure("RoleCodeAlreadyExists", "Role code already exists.");
        }

        var role = Role.Create(command.Code, command.RoleName, command.Description);
        roleRepository.Add(role);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<RoleResponse>.Success(new RoleResponse(
            role.Id,
            role.Code,
            role.RoleName,
            role.Description,
            Array.Empty<string>()));
    }
}

public sealed record UpdateRoleCommand(
    int RoleId,
    string RoleName,
    string? Description) : IRequest<Result<RoleResponse>>;

public sealed class UpdateRoleCommandValidator : AbstractValidator<UpdateRoleCommand>
{
    public UpdateRoleCommandValidator()
    {
        RuleFor(command => command.RoleId)
            .GreaterThan(0);

        RuleFor(command => command.RoleName)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(command => command.Description)
            .MaximumLength(255);
    }
}

public sealed class UpdateRoleCommandHandler(
    IRoleRepository roleRepository,
    IRolePermissionRepository rolePermissionRepository,
    IPermissionRepository permissionRepository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateRoleCommand, Result<RoleResponse>>
{
    public async Task<Result<RoleResponse>> Handle(
        UpdateRoleCommand command,
        CancellationToken cancellationToken)
    {
        var role = await roleRepository.GetByIdAsync(command.RoleId, cancellationToken);

        if (role is null)
        {
            return Result<RoleResponse>.Failure("RoleNotFound", "Role was not found.");
        }

        role.Update(command.RoleName, command.Description);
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
            permissions.Select(permission => permission.Code).OrderBy(code => code).ToArray()));
    }
}

public sealed record AssignRolePermissionsCommand(
    int RoleId,
    IReadOnlyCollection<int> PermissionIds) : IRequest<Result<RoleResponse>>;

public sealed class AssignRolePermissionsCommandValidator : AbstractValidator<AssignRolePermissionsCommand>
{
    public AssignRolePermissionsCommandValidator()
    {
        RuleFor(command => command.RoleId)
            .GreaterThan(0);

        RuleFor(command => command.PermissionIds)
            .NotNull();
    }
}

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

        var permissionIds = command.PermissionIds
            .Where(permissionId => permissionId > 0)
            .Distinct()
            .ToArray();

        var permissions = await permissionRepository.GetByIdsAsync(permissionIds, cancellationToken);

        if (permissions.Count != permissionIds.Length)
        {
            return Result<RoleResponse>.Failure("PermissionNotFound", "One or more permissions were not found.");
        }

        var existingRolePermissions = await rolePermissionRepository.GetByRoleIdAsync(role.Id, cancellationToken);
        rolePermissionRepository.RemoveRange(existingRolePermissions);

        var utcNow = DateTime.UtcNow;

        foreach (var permissionId in permissionIds)
        {
            rolePermissionRepository.Add(RolePermission.Create(role.Id, permissionId, utcNow));
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<RoleResponse>.Success(new RoleResponse(
            role.Id,
            role.Code,
            role.RoleName,
            role.Description,
            permissions.Select(permission => permission.Code).OrderBy(code => code).ToArray()));
    }
}
