using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SystemTourTravel.Modules.Auth.Application.Features.RoleManagement.CreateRole
{
    public sealed class CreateRoleCommandValidator : AbstractValidator<CreateRoleCommand>
    {
        public CreateRoleCommandValidator()
        {
            RuleFor(command => command.Code)
                .NotEmpty()
                .MaximumLength(50);

            RuleFor(command => command.RoleName)
                .NotEmpty()
                .MaximumLength(100);

            RuleFor(command => command.Description)
                .MaximumLength(255);
        }
    }
}
