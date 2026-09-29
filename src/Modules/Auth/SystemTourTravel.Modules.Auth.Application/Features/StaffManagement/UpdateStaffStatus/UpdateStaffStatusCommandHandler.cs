using MediatR;
using SystemTourTravel.BuildingBlocks.Results;
using SystemTourTravel.Modules.Auth.Application.Abstractions.AccessControl;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Authentication;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Persistence;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Users;
using SystemTourTravel.Modules.Auth.Application.Common.Auth;
using SystemTourTravel.Modules.Auth.Domain.Users;

namespace SystemTourTravel.Modules.Auth.Application.Features.StaffManagement.UpdateStaffStatus;

public sealed class UpdateStaffStatusCommandHandler(
    ICurrentUserContext currentUserContext,
    IUserRepository userRepository,
    IUserRoleRepository userRoleRepository,
    IStaffReadService staffReadService,
    IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateStaffStatusCommand, Result<StaffResponse>>
{
    public async Task<Result<StaffResponse>> Handle(
        UpdateStaffStatusCommand command,
        CancellationToken cancellationToken)
    {
        if (!currentUserContext.IsInRole(AuthRoleCodes.Admin)
            && !currentUserContext.IsInRole(AuthRoleCodes.Owner))
        {
            return Result<StaffResponse>.Failure(
                "StaffManagementForbidden",
                "Only admin or owner accounts can update staff status.");
        }

        var user = await userRepository.GetByIdAsync(command.StaffId, cancellationToken);

        if (user is null)
        {
            return Result<StaffResponse>.Failure("StaffNotFound", "Staff account was not found.");
        }

        if (!await userRoleRepository.HasRoleAsync(user.Id, AuthRoleCodes.Staff, cancellationToken))
        {
            return Result<StaffResponse>.Failure(
                "TargetUserIsNotStaff",
                "Only staff accounts can be managed through this endpoint.");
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

        var response = await staffReadService.GetStaffByIdAsync(user.Id, cancellationToken);
        return response is null
            ? Result<StaffResponse>.Failure("StaffNotFound", "Staff account was not found.")
            : Result<StaffResponse>.Success(response);
    }
}
