using FluentValidation;

namespace SystemTourTravel.Modules.Auth.Application.Features.UserAccessManagement.AssignUserRoles;

public sealed class AssignUserRolesCommandValidator : AbstractValidator<AssignUserRolesCommand>
{
    public AssignUserRolesCommandValidator()
    {
        RuleFor(command => command.UserId)
            .NotEmpty();

        RuleFor(command => command.RoleIds)
            .NotNull();
    }
}
