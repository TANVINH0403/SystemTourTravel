using FluentValidation;

namespace SystemTourTravel.Modules.Auth.Application.Features.AccountManagement.SoftDeleteAccount;

public sealed class SoftDeleteAccountCommandValidator : AbstractValidator<SoftDeleteAccountCommand>
{
    public SoftDeleteAccountCommandValidator()
    {
        RuleFor(command => command.AccountId).NotEmpty();
        RuleFor(command => command.Reason).NotEmpty().MaximumLength(500);
    }
}
