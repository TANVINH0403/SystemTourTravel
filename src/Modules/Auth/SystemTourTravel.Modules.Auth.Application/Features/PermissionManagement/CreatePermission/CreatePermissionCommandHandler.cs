using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SystemTourTravel.BuildingBlocks.Results;
using SystemTourTravel.Modules.Auth.Application.Abstractions.AccessControl;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Persistence;
using SystemTourTravel.Modules.Auth.Domain.Accounts;

namespace SystemTourTravel.Modules.Auth.Application.Features.PermissionManagement.CreatePermission
{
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
                permission.Description,
                permission.IsActive,
                permission.IsSystem));
        }
    }
}
