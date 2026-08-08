using FluentValidation;
using MediatR;
using SystemTourTravel.BuildingBlocks.Results;
using SystemTourTravel.Modules.Auth.Application.Abstractions.AccessControl;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Persistence;
using SystemTourTravel.Modules.Auth.Domain.Users;

namespace SystemTourTravel.Modules.Auth.Application.Features.PermissionManagement;

public sealed record PermissionResponse(
    int Id,
    string Code,
    string Name,
    string Group,
    string? Description);

public sealed record GetPermissionsQuery : IRequest<Result<IReadOnlyCollection<PermissionResponse>>>;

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

public sealed record CreatePermissionCommand(
    string Code,
    string Name,
    string Group,
    string? Description) : IRequest<Result<PermissionResponse>>;

public sealed class CreatePermissionCommandValidator : AbstractValidator<CreatePermissionCommand>
{
    public CreatePermissionCommandValidator()
    {
        RuleFor(command => command.Code)
            .NotEmpty()
            .MaximumLength(50);

        RuleFor(command => command.Name)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(command => command.Group)
            .NotEmpty()
            .MaximumLength(50);

        RuleFor(command => command.Description)
            .MaximumLength(255);
    }
}

public sealed class CreatePermissionCommandHandler(
    IPermissionRepository permissionRepository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CreatePermissionCommand, Result<PermissionResponse>>
{
    public async Task<Result<PermissionResponse>> Handle(
        CreatePermissionCommand command,
        CancellationToken cancellationToken)
    {
        var code = command.Code.Trim().ToUpperInvariant();

        if (await permissionRepository.ExistsByCodeAsync(code, excludedPermissionId: null, cancellationToken))
        {
            return Result<PermissionResponse>.Failure("PermissionCodeAlreadyExists", "Permission code already exists.");
        }

        var permission = Permission.Create(command.Code, command.Name, command.Group, command.Description);
        permissionRepository.Add(permission);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<PermissionResponse>.Success(new PermissionResponse(
            permission.Id,
            permission.Code,
            permission.Name,
            permission.Group,
            permission.Description));
    }
}

public sealed record UpdatePermissionCommand(
    int PermissionId,
    string Name,
    string Group,
    string? Description) : IRequest<Result<PermissionResponse>>;

public sealed class UpdatePermissionCommandValidator : AbstractValidator<UpdatePermissionCommand>
{
    public UpdatePermissionCommandValidator()
    {
        RuleFor(command => command.PermissionId)
            .GreaterThan(0);

        RuleFor(command => command.Name)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(command => command.Group)
            .NotEmpty()
            .MaximumLength(50);

        RuleFor(command => command.Description)
            .MaximumLength(255);
    }
}

public sealed class UpdatePermissionCommandHandler(
    IPermissionRepository permissionRepository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<UpdatePermissionCommand, Result<PermissionResponse>>
{
    public async Task<Result<PermissionResponse>> Handle(
        UpdatePermissionCommand command,
        CancellationToken cancellationToken)
    {
        var permission = await permissionRepository.GetByIdAsync(command.PermissionId, cancellationToken);

        if (permission is null)
        {
            return Result<PermissionResponse>.Failure("PermissionNotFound", "Permission was not found.");
        }

        permission.Update(command.Name, command.Group, command.Description);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<PermissionResponse>.Success(new PermissionResponse(
            permission.Id,
            permission.Code,
            permission.Name,
            permission.Group,
            permission.Description));
    }
}
