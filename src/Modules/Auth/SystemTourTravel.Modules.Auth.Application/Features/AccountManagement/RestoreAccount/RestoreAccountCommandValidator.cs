using FluentValidation;

namespace SystemTourTravel.Modules.Auth.Application.Features.AccountManagement.RestoreAccount;

public sealed class RestoreAccountCommandValidator : AbstractValidator<RestoreAccountCommand>
{
    public RestoreAccountCommandValidator()
    {
        RuleFor(command => command.AccountId).NotEmpty();
    }
}
