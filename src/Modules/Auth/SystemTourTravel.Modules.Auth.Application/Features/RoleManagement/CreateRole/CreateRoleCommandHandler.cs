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

namespace SystemTourTravel.Modules.Auth.Application.Features.RoleManagement.CreateRole
{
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
                role.IsActive,
                role.IsSystem,
                Array.Empty<string>()));
        }
    }
}
