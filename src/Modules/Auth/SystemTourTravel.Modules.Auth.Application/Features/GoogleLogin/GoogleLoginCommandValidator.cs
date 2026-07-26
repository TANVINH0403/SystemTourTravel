using FluentValidation;

namespace SystemTourTravel.Modules.Auth.Application.Features.GoogleLogin;

public sealed class GoogleLoginCommandValidator : AbstractValidator<GoogleLoginCommand>
{
    public GoogleLoginCommandValidator()
    {
        RuleFor(command => command.IdToken)
            .NotEmpty()
            .MaximumLength(4096);
    }
}
