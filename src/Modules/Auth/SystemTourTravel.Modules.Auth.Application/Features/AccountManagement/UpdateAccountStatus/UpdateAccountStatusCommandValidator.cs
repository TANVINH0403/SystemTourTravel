using FluentValidation;
using SystemTourTravel.Modules.Auth.Domain.Users;

namespace SystemTourTravel.Modules.Auth.Application.Features.AccountManagement.UpdateAccountStatus
{
    public sealed class UpdateAccountStatusCommandValidator : AbstractValidator<UpdateAccountStatusCommand>
    {
        public UpdateAccountStatusCommandValidator()
        {
            RuleFor(command => command.UserId)
                .NotEmpty();

            RuleFor(command => command.Status)
                .NotEmpty()
                .Must(status => IsSupportedStatus(status))
                .WithMessage("Status must be Active or Locked.");
        }

        private static bool IsSupportedStatus(string status)
        {
            return string.Equals(status, nameof(UserStatus.Active), StringComparison.OrdinalIgnoreCase)
                || string.Equals(status, nameof(UserStatus.Locked), StringComparison.OrdinalIgnoreCase);
        }
    }
}
