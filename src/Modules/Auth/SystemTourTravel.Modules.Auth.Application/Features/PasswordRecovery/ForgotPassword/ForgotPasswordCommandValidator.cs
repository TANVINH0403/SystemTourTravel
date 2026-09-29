using FluentValidation;
using SystemTourTravel.Modules.Auth.Application.Common.Auth;

namespace SystemTourTravel.Modules.Auth.Application.Features.PasswordRecovery.ForgotPassword;

public sealed class ForgotPasswordCommandValidator : AbstractValidator<ForgotPasswordCommand>
{
    public ForgotPasswordCommandValidator()
    {
        RuleFor(command => command.Email)
            .NotEmpty()
            .MaximumLength(255)
            .EmailAddress()
            .Must(AuthEmailRules.IsAllowedLoginEmail)
            .WithMessage($"Email must use one of these domains: {AuthEmailRules.CustomerDomain}, {AuthEmailRules.StaffDomain}, {AuthEmailRules.OwnerDomain}, {AuthEmailRules.AdminDomain}.");
    }
}
