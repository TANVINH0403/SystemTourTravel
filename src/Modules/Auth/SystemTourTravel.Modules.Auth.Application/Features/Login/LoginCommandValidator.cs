using FluentValidation;
using SystemTourTravel.Modules.Auth.Application.Common.Auth;

namespace SystemTourTravel.Modules.Auth.Application.Features.Login;

public sealed class LoginCommandValidator : AbstractValidator<LoginCommand>
{
    public LoginCommandValidator()
    {
        RuleFor(command => command.Email)
            .NotEmpty()
            .MaximumLength(255)
            .EmailAddress()
            .Must(AuthEmailRules.IsAllowedLoginEmail)
            .WithMessage($"Email must use one of these domains: {AuthEmailRules.CustomerDomain}, {AuthEmailRules.StaffDomain}, {AuthEmailRules.OwnerDomain}, {AuthEmailRules.AdminDomain}.");

        RuleFor(command => command.Password)
            .NotEmpty()
            .MaximumLength(100);
    }
}
