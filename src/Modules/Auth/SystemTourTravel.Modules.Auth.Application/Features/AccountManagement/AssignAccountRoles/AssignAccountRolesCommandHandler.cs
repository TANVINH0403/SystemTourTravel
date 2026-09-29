using MediatR;
using SystemTourTravel.BuildingBlocks.Results;
using SystemTourTravel.Modules.Auth.Application.Abstractions.AccessControl;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Authentication;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Persistence;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Users;
using SystemTourTravel.Modules.Auth.Application.Common.Auth;
using SystemTourTravel.Modules.Auth.Domain.Users;

namespace SystemTourTravel.Modules.Auth.Application.Features.AccountManagement.AssignAccountRoles;

public sealed class AssignAccountRolesCommandHandler(
    ICurrentUserContext currentUserContext,
    IUserRepository userRepository,
    IRoleRepository roleRepository,
    IUserRoleRepository userRoleRepository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<AssignAccountRolesCommand, Result<AccountRolesResponse>>
{
    public async Task<Result<AccountRolesResponse>> Handle(
        AssignAccountRolesCommand command,
        CancellationToken cancellationToken)
    {
        if (!currentUserContext.IsInRole(AuthRoleCodes.Admin))
        {
            return Result<AccountRolesResponse>.Failure(
                "OnlyAdminCanAssignRoles",
                "Only admin accounts can assign roles.");
        }

        var user = await userRepository.GetByIdAsync(command.UserId, cancellationToken);

        if (user is null)
        {
            return Result<AccountRolesResponse>.Failure("UserNotFound", "User was not found.");
        }

        var currentRoleCodes = await userRoleRepository.GetRoleCodesByUserIdAsync(user.Id, cancellationToken);

        if (currentRoleCodes.Contains(AuthRoleCodes.Admin, StringComparer.OrdinalIgnoreCase)
            || currentRoleCodes.Contains(AuthRoleCodes.Owner, StringComparer.OrdinalIgnoreCase))
        {
            return Result<AccountRolesResponse>.Failure(
                "ProtectedUserRolesCannotBeChanged",
                "Admin and owner roles cannot be changed through the general role endpoint.");
        }

        var roleIds = command.RoleIds
            .Where(roleId => roleId > 0)
            .Distinct()
            .ToArray();

        var roles = await roleRepository.GetByIdsAsync(roleIds, cancellationToken);

        if (roles.Count != roleIds.Length)
        {
            return Result<AccountRolesResponse>.Failure("RoleNotFound", "One or more roles were not found.");
        }

        var protectedRoleCode = roles
            .Select(role => role.Code)
            .FirstOrDefault(roleCode => roleCode is AuthRoleCodes.Admin or AuthRoleCodes.Owner);

        if (protectedRoleCode is not null)
        {
            return Result<AccountRolesResponse>.Failure(
                "ProtectedRoleNotAssignable",
                $"Role '{protectedRoleCode}' cannot be assigned through the general role endpoint.");
        }

        var existingUserRoles = await userRoleRepository.GetByUserIdAsync(user.Id, cancellationToken);
        userRoleRepository.RemoveRange(existingUserRoles);

        var utcNow = DateTime.UtcNow;

        foreach (var roleId in roleIds)
        {
            userRoleRepository.Add(UserRole.Create(user.Id, roleId, utcNow));
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<AccountRolesResponse>.Success(new AccountRolesResponse(
            user.Id,
            roles.Select(role => role.Code).OrderBy(code => code).ToArray()));
    }
}
