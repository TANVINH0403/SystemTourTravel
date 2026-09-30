using FluentValidation;
using SystemTourTravel.Modules.Auth.Application.Common.Auth;

namespace SystemTourTravel.Modules.Auth.Application.Features.Register;

public sealed class RegisterCommandValidator : AbstractValidator<RegisterCommand>
{
    public RegisterCommandValidator()
    {
        RuleFor(command => command.Email)
            .NotEmpty()
            .MaximumLength(255)
            .EmailAddress()
            .Must(AuthEmailRules.IsCustomerEmail)
            .WithMessage($"Customer email must use {AuthEmailRules.CustomerDomain} domain.");

        RuleFor(command => command.UserName)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(command => command.Password)
            .NotEmpty()
            .MinimumLength(8)
            .MaximumLength(100)
            .Matches("[A-Z]")
            .WithMessage("Password must contain at least one uppercase letter.")
            .Matches("[a-z]")
            .WithMessage("Password must contain at least one lowercase letter.")
            .Matches("[0-9]")
            .WithMessage("Password must contain at least one digit.")
            .Matches(@"[\W_]")
            .WithMessage("Password must contain at least one special character.")
            .Must(password => !password.Contains(' '))
            .WithMessage("Password must not contain spaces.");


        RuleFor(command => command.ConfirmPassword)
            .Equal(command => command.Password)
            .WithMessage("Confirm password must match password.");
    }
}
