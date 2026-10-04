using SystemTourTravel.Modules.Auth.Application.Abstractions.AccessControl;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Persistence;

namespace SystemTourTravel.Modules.Auth.Application.Features.PermissionManagement.UpdatePermissionStatus;

public sealed class UpdatePermissionStatusCommandHandler(
    IPermissionRepository permissionRepository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<UpdatePermissionStatusCommand, Result<PermissionResponse>>
{
    public async Task<Result<PermissionResponse>> Handle(
        UpdatePermissionStatusCommand command,
        CancellationToken cancellationToken)
    {
        var permission = await permissionRepository.GetByIdAsync(command.PermissionId, cancellationToken);

        if (permission is null)
        {
            return Result<PermissionResponse>.Failure("PermissionNotFound", "Permission was not found.");
        }

        if (permission.Version != command.ExpectedVersion)
        {
            return Result<PermissionResponse>.Failure("ConcurrencyConflict", "Permission changed. Reload it before saving.");
        }

        if (command.IsActive is not bool isActive)
        {
            return Result<PermissionResponse>.Failure(
                "PermissionStatusRequired",
                "Permission status is required.");
        }

        if (!isActive && permission.IsSystem)
        {
            return Result<PermissionResponse>.Failure(
                "SystemPermissionStatusProtected",
                "System permissions cannot be deactivated.");
        }

        if (isActive)
        {
            permission.Activate();
        }
        else
        {
            permission.Deactivate();
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<PermissionResponse>.Success(new PermissionResponse(
            permission.Id,
            permission.Code,
            permission.Name,
            permission.Group,
            permission.Description,
            permission.IsActive,
            permission.IsSystem,
            permission.Version));
    }
}
