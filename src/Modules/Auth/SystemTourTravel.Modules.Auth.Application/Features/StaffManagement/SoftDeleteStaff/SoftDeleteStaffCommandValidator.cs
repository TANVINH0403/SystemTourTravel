using FluentValidation;

namespace SystemTourTravel.Modules.Auth.Application.Features.StaffManagement.SoftDeleteStaff;

public sealed class SoftDeleteStaffCommandValidator : AbstractValidator<SoftDeleteStaffCommand>
{
    public SoftDeleteStaffCommandValidator()
    {
        RuleFor(command => command.StaffId).NotEmpty();
        RuleFor(command => command.Reason).NotEmpty().MaximumLength(500);
    }
}
