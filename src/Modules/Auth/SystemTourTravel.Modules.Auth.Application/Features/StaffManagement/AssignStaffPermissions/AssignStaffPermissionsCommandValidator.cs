using FluentValidation;

namespace SystemTourTravel.Modules.Auth.Application.Features.StaffManagement.AssignStaffPermissions;

public sealed class AssignStaffPermissionsCommandValidator : AbstractValidator<AssignStaffPermissionsCommand>
{
    public AssignStaffPermissionsCommandValidator()
    {
        RuleFor(command => command.StaffId)
            .NotEmpty();

        RuleFor(command => command.PermissionIds)
            .NotNull();
    }
}
