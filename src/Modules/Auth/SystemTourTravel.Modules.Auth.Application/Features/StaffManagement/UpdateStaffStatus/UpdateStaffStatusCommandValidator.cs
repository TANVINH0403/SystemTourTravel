using FluentValidation;
using SystemTourTravel.Modules.Auth.Domain.Users;

namespace SystemTourTravel.Modules.Auth.Application.Features.StaffManagement.UpdateStaffStatus;

public sealed class UpdateStaffStatusCommandValidator : AbstractValidator<UpdateStaffStatusCommand>
{
    public UpdateStaffStatusCommandValidator()
    {
        RuleFor(command => command.StaffId)
            .NotEmpty();

        RuleFor(command => command.Status)
            .NotEmpty()
            .Must(status => string.Equals(status, nameof(UserStatus.Active), StringComparison.OrdinalIgnoreCase)
                || string.Equals(status, nameof(UserStatus.Locked), StringComparison.OrdinalIgnoreCase))
            .WithMessage("Status must be Active or Locked.");
    }
}
