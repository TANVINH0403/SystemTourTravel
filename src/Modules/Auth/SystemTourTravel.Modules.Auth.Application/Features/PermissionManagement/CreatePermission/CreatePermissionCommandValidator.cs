using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SystemTourTravel.Modules.Auth.Application.Features.PermissionManagement.CreatePermission
{
    public sealed class CreatePermissionCommandValidator : AbstractValidator<CreatePermissionCommand>
    {
        public CreatePermissionCommandValidator()
        {
            RuleFor(command => command.Code)
                .NotEmpty()
                .MaximumLength(50);

            RuleFor(command => command.Name)
                .NotEmpty()
                .MaximumLength(100);

            RuleFor(command => command.Group)
                .NotEmpty()
                .MaximumLength(50);

            RuleFor(command => command.Description)
                .MaximumLength(255);
        }
    }
}
