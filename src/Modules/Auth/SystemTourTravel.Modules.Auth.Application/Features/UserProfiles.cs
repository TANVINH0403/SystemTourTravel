using FluentValidation;
using MediatR;
using SystemTourTravel.BuildingBlocks.Results;
using SystemTourTravel.Modules.Auth.Application.Abstractions.AccessControl;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Persistence;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Users;
using SystemTourTravel.Modules.Auth.Domain.Users;

namespace SystemTourTravel.Modules.Auth.Application.Features.UserProfiles;

public sealed record AuthUserResponse(
    Guid UserId,
    string Email,
    bool EmailVerified,
    string Status,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    IReadOnlyCollection<string> Roles,
    IReadOnlyCollection<int> DirectPermissionIds,
    IReadOnlyCollection<string> DirectPermissions,
    IReadOnlyCollection<string> EffectivePermissions);

public sealed record GetCurrentUserQuery(Guid UserId) : IRequest<Result<AuthUserResponse>>;

public sealed record GetUsersQuery(
    string? Search,
    string? RoleCode,
    UserStatus? Status) : IRequest<Result<IReadOnlyCollection<AuthUserResponse>>>;

public sealed record GetUserByIdQuery(Guid UserId) : IRequest<Result<AuthUserResponse>>;

public sealed record UpdateUserStatusCommand(Guid UserId, string Status) : IRequest<Result<AuthUserResponse>>;

public sealed class GetCurrentUserQueryHandler(
    IUserRepository userRepository,
    IUserRoleRepository userRoleRepository,
    IUserPermissionRepository userPermissionRepository)
    : IRequestHandler<GetCurrentUserQuery, Result<AuthUserResponse>>
{
    public async Task<Result<AuthUserResponse>> Handle(
        GetCurrentUserQuery query,
        CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByIdAsync(query.UserId, cancellationToken);

        if (user is null)
        {
            return Result<AuthUserResponse>.Failure("UserNotFound", "User was not found.");
        }

        return Result<AuthUserResponse>.Success(
            await AuthUserResponseFactory.CreateAsync(
                user,
                userRoleRepository,
                userPermissionRepository,
                cancellationToken));
    }
}

public sealed class GetUsersQueryHandler(
    IUserRepository userRepository,
    IUserRoleRepository userRoleRepository,
    IUserPermissionRepository userPermissionRepository)
    : IRequestHandler<GetUsersQuery, Result<IReadOnlyCollection<AuthUserResponse>>>
{
    public async Task<Result<IReadOnlyCollection<AuthUserResponse>>> Handle(
        GetUsersQuery query,
        CancellationToken cancellationToken)
    {
        var users = await userRepository.GetUsersAsync(query.Search, query.Status, cancellationToken);
        var roleCodeFilter = query.RoleCode?.Trim().ToUpperInvariant();
        var responses = new List<AuthUserResponse>();

        foreach (var user in users)
        {
            var response = await AuthUserResponseFactory.CreateAsync(
                user,
                userRoleRepository,
                userPermissionRepository,
                cancellationToken);

            if (!string.IsNullOrWhiteSpace(roleCodeFilter)
                && !response.Roles.Contains(roleCodeFilter, StringComparer.OrdinalIgnoreCase))
            {
                continue;
            }

            responses.Add(response);
        }

        return Result<IReadOnlyCollection<AuthUserResponse>>.Success(responses);
    }
}

public sealed class GetUserByIdQueryHandler(
    IUserRepository userRepository,
    IUserRoleRepository userRoleRepository,
    IUserPermissionRepository userPermissionRepository)
    : IRequestHandler<GetUserByIdQuery, Result<AuthUserResponse>>
{
    public async Task<Result<AuthUserResponse>> Handle(
        GetUserByIdQuery query,
        CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByIdAsync(query.UserId, cancellationToken);

        if (user is null)
        {
            return Result<AuthUserResponse>.Failure("UserNotFound", "User was not found.");
        }

        return Result<AuthUserResponse>.Success(
            await AuthUserResponseFactory.CreateAsync(
                user,
                userRoleRepository,
                userPermissionRepository,
                cancellationToken));
    }
}

public sealed class UpdateUserStatusCommandValidator : AbstractValidator<UpdateUserStatusCommand>
{
    public UpdateUserStatusCommandValidator()
    {
        RuleFor(command => command.UserId)
            .NotEmpty();

        RuleFor(command => command.Status)
            .NotEmpty()
            .Must(status => IsSupportedStatus(status))
            .WithMessage("Status must be Active or Locked.");
    }

    private static bool IsSupportedStatus(string status)
    {
        return string.Equals(status, nameof(UserStatus.Active), StringComparison.OrdinalIgnoreCase)
            || string.Equals(status, nameof(UserStatus.Locked), StringComparison.OrdinalIgnoreCase);
    }
}

public sealed class UpdateUserStatusCommandHandler(
    IUserRepository userRepository,
    IUserRoleRepository userRoleRepository,
    IUserPermissionRepository userPermissionRepository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateUserStatusCommand, Result<AuthUserResponse>>
{
    public async Task<Result<AuthUserResponse>> Handle(
        UpdateUserStatusCommand command,
        CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByIdAsync(command.UserId, cancellationToken);

        if (user is null)
        {
            return Result<AuthUserResponse>.Failure("UserNotFound", "User was not found.");
        }

        var utcNow = DateTime.UtcNow;

        if (string.Equals(command.Status, nameof(UserStatus.Locked), StringComparison.OrdinalIgnoreCase))
        {
            user.Lock(utcNow);
        }
        else
        {
            user.Unlock(utcNow);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<AuthUserResponse>.Success(
            await AuthUserResponseFactory.CreateAsync(
                user,
                userRoleRepository,
                userPermissionRepository,
                cancellationToken));
    }
}

internal static class AuthUserResponseFactory
{
    public static async Task<AuthUserResponse> CreateAsync(
        User user,
        IUserRoleRepository userRoleRepository,
        IUserPermissionRepository userPermissionRepository,
        CancellationToken cancellationToken)
    {
        var roleCodes = await userRoleRepository.GetRoleCodesByUserIdAsync(user.Id, cancellationToken);
        var rolePermissionCodes = await userRoleRepository.GetPermissionCodesByUserIdAsync(user.Id, cancellationToken);
        var directUserPermissions = await userPermissionRepository.GetByUserIdAsync(user.Id, cancellationToken);
        var directPermissionCodes = await userPermissionRepository.GetPermissionCodesByUserIdAsync(user.Id, cancellationToken);
        var effectivePermissionCodes = rolePermissionCodes
            .Concat(directPermissionCodes)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(code => code)
            .ToArray();

        return new AuthUserResponse(
            user.Id,
            user.Email,
            user.EmailVerified,
            user.Status.ToString(),
            user.CreatedAt,
            user.UpdatedAt,
            roleCodes.OrderBy(code => code).ToArray(),
            directUserPermissions.Select(permission => permission.PermissionId).OrderBy(permissionId => permissionId).ToArray(),
            directPermissionCodes.OrderBy(code => code).ToArray(),
            effectivePermissionCodes);
    }
}
