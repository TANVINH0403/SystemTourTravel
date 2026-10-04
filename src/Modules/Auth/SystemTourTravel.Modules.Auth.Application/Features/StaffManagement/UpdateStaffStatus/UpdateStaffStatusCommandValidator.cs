using SystemTourTravel.Modules.Auth.Domain.Accounts;

namespace SystemTourTravel.Modules.Auth.Application.Features.StaffManagement.UpdateStaffStatus;

public sealed class UpdateStaffStatusCommandValidator : AbstractValidator<UpdateStaffStatusCommand>
{
    public UpdateStaffStatusCommandValidator()
    {
        RuleFor(command => command.StaffId)
            .NotEmpty();

        RuleFor(command => command.Status)
            .Must(status => status is AccountStatus.Active or AccountStatus.Locked)
            .WithMessage("Status must be Active or Locked.");

        RuleFor(command => command.ExpectedVersion).NotNull().GreaterThanOrEqualTo(0);
    }
}
