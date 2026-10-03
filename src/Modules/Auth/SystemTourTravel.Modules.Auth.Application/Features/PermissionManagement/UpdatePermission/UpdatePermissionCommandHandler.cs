using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SystemTourTravel.BuildingBlocks.Results;
using SystemTourTravel.Modules.Auth.Application.Abstractions.AccessControl;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Persistence;

namespace SystemTourTravel.Modules.Auth.Application.Features.PermissionManagement.updatePermission
{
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
                permission.Description,
                permission.IsActive,
                permission.IsSystem));
        }
    }
}
