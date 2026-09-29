using FluentValidation;
using SystemTourTravel.Modules.Auth.Application.Common.Auth;

namespace SystemTourTravel.Modules.Auth.Application.Features.PasswordRecovery.ResetPassword;

public sealed class ResetPasswordCommandValidator : AbstractValidator<ResetPasswordCommand>
{
    public ResetPasswordCommandValidator()
    {
        RuleFor(command => command.Email)
            .NotEmpty()
            .MaximumLength(255)
            .EmailAddress()
            .Must(AuthEmailRules.IsAllowedLoginEmail)
            .WithMessage($"Email must use one of these domains: {AuthEmailRules.CustomerDomain}, {AuthEmailRules.StaffDomain}, {AuthEmailRules.OwnerDomain}, {AuthEmailRules.AdminDomain}.");

        RuleFor(command => command.OtpCode)
            .NotEmpty()
            .MaximumLength(20);

        RuleFor(command => command.NewPassword)
            .NotEmpty()
            .MinimumLength(8)
            .MaximumLength(100);

        RuleFor(command => command.ConfirmPassword)
            .Equal(command => command.NewPassword)
            .WithMessage("Confirm password must match new password.");
    }
}
