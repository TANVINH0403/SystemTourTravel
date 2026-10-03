using FluentValidation;

namespace SystemTourTravel.Modules.Auth.Application.Features.StaffManagement.RestoreStaff;

public sealed class RestoreStaffCommandValidator : AbstractValidator<RestoreStaffCommand>
{
    public RestoreStaffCommandValidator()
    {
        RuleFor(command => command.StaffId).NotEmpty();
    }
}
