using FluentValidation;

namespace SystemTourTravel.Modules.Auth.Application.Features.Login;

public sealed class LoginCommandValidator : AbstractValidator<LoginCommand>
{
    public LoginCommandValidator()
    {
        RuleFor(command => command.Email)
            .NotEmpty()
            .MaximumLength(255)
            .EmailAddress();

        RuleFor(command => command.Password)
            .NotEmpty()
            .MaximumLength(100);
    }
}
