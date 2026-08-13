using FluentValidation;
using SystemTourTravel.Modules.Auth.Application.Common.Auth;

namespace SystemTourTravel.Modules.Auth.Application.Features.PasswordRecovery.ResendRegisterOtp;

public sealed class ResendRegisterOtpCommandValidator : AbstractValidator<ResendRegisterOtpCommand>
{
    public ResendRegisterOtpCommandValidator()
    {
        RuleFor(command => command.Email)
            .NotEmpty()
            .MaximumLength(255)
            .EmailAddress()
            .Must(AuthEmailRules.IsCustomerEmail)
            .WithMessage($"Customer email must use {AuthEmailRules.CustomerDomain} domain.");
    }
}
