using MediatR;
using SystemTourTravel.BuildingBlocks.Results;
using SystemTourTravel.Modules.Auth.Application.Abstractions.AccessControl;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Persistence;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Users;
using SystemTourTravel.Modules.Auth.Application.Common.Auth;
using SystemTourTravel.Modules.Auth.Domain.Users;

namespace SystemTourTravel.Modules.Auth.Application.Features.UserAccessManagement.AssignUserRoles;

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
