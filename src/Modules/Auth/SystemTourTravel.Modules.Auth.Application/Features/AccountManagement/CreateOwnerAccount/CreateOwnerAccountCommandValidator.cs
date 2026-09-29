using FluentValidation;
using SystemTourTravel.Modules.Auth.Application.Common.Auth;

namespace SystemTourTravel.Modules.Auth.Application.Features.AccountManagement.CreateOwnerAccount;

public sealed class CreateOwnerAccountCommandValidator : AbstractValidator<CreateOwnerAccountCommand>
{
    public CreateOwnerAccountCommandValidator()
    {
        RuleFor(command => command.Email)
            .NotEmpty()
            .MaximumLength(255)
            .EmailAddress()
            .Must(AuthEmailRules.IsOwnerEmail)
            .WithMessage($"Owner email must use {AuthEmailRules.OwnerDomain} domain.");

        RuleFor(command => command.Password)
            .NotEmpty()
            .MinimumLength(8)
            .MaximumLength(100);

        RuleFor(command => command.ConfirmPassword)
            .Equal(command => command.Password)
            .WithMessage("Confirm password must match password.");
    }
}
