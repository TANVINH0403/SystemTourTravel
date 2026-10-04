using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SystemTourTravel.Modules.Auth.Application.Features.RoleManagement.AssignRole
{
    public sealed class AssignRolePermissionsCommandValidator : AbstractValidator<AssignRolePermissionsCommand>
    {
        public AssignRolePermissionsCommandValidator()
        {
            RuleFor(command => command.RoleId)
                .GreaterThan(0);

            RuleFor(command => command.PermissionIds)
                .NotNull();

            RuleFor(command => command.ExpectedVersion).NotNull().GreaterThanOrEqualTo(0);
        }
    }
}
