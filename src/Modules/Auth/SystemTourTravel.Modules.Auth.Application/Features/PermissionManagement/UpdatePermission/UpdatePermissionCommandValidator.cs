using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SystemTourTravel.Modules.Auth.Application.Features.PermissionManagement.updatePermission
{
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

            RuleFor(command => command.ExpectedVersion).NotNull().GreaterThanOrEqualTo(0);
        }
    }
}
