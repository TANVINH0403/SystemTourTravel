using SystemTourTravel.Modules.Auth.Domain.Accounts;

namespace SystemTourTravel.Modules.Auth.Application.Features.AccountManagement.UpdateAccountStatus
{
    public sealed class UpdateAccountStatusCommandValidator : AbstractValidator<UpdateAccountStatusCommand>
    {
        public UpdateAccountStatusCommandValidator()
        {
            RuleFor(command => command.AccountId)
                .NotEmpty();

            RuleFor(command => command.Status)
                .Must(status => status is AccountStatus.Active or AccountStatus.Locked)
                .WithMessage("Status must be Active or Locked.");

            RuleFor(command => command.ExpectedVersion).NotNull().GreaterThanOrEqualTo(0);
        }
    }
}
