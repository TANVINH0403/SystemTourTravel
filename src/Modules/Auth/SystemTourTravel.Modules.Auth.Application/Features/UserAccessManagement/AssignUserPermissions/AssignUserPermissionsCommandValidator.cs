using FluentValidation;

namespace SystemTourTravel.Modules.Auth.Application.Features.UserAccessManagement.AssignUserPermissions;

public sealed class AssignUserPermissionsCommandValidator : AbstractValidator<AssignUserPermissionsCommand>
{
    public AssignUserPermissionsCommandValidator()
    {
        RuleFor(command => command.UserId)
            .NotEmpty();

        RuleFor(command => command.PermissionIds)
            .NotNull();
    }
}
