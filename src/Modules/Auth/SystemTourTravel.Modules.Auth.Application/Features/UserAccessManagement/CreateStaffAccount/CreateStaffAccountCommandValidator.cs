using FluentValidation;
using SystemTourTravel.Modules.Auth.Application.Common.Auth;

namespace SystemTourTravel.Modules.Auth.Application.Features.UserAccessManagement.CreateStaffAccount;

public sealed class CreateStaffAccountCommandValidator : AbstractValidator<CreateStaffAccountCommand>
{
    public CreateStaffAccountCommandValidator()
    {
        RuleFor(command => command.Email)
            .NotEmpty()
            .MaximumLength(255)
            .EmailAddress()
            .Must(AuthEmailRules.IsStaffEmail)
            .WithMessage($"Staff email must use {AuthEmailRules.StaffDomain} domain.");

        RuleFor(command => command.Password)
            .NotEmpty()
            .MinimumLength(8)
            .MaximumLength(100);

        RuleFor(command => command.ConfirmPassword)
            .Equal(command => command.Password)
            .WithMessage("Confirm password must match password.");

        RuleFor(command => command.PermissionIds)
            .NotNull();
    }
}
