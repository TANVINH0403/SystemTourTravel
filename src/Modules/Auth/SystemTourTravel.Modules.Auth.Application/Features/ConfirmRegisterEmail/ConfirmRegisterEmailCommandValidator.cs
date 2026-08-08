using FluentValidation;
using SystemTourTravel.Modules.Auth.Application.Common.Auth;

namespace SystemTourTravel.Modules.Auth.Application.Features.ConfirmRegisterEmail;

public sealed class ConfirmRegisterEmailCommandValidator : AbstractValidator<ConfirmRegisterEmailCommand>
{
    public ConfirmRegisterEmailCommandValidator()
    {
        RuleFor(command => command.Email)
            .NotEmpty()
            .MaximumLength(255)
            .EmailAddress()
            .Must(AuthEmailRules.IsCustomerEmail)
            .WithMessage($"Customer email must use {AuthEmailRules.CustomerDomain} domain.");

        RuleFor(command => command.OtpCode)
            .NotEmpty()
            .Length(6)
            .Matches("^[0-9]{6}$");
    }
}
