
namespace SystemTourTravel.Modules.Auth.Application.Features.RoleManagement.UpdateRoleStatus;

public sealed class UpdateRoleStatusCommandValidator : AbstractValidator<UpdateRoleStatusCommand>
{
    public UpdateRoleStatusCommandValidator()
    {
        RuleFor(command => command.RoleId)
            .GreaterThan(0);

        RuleFor(command => command.IsActive)
            .NotNull();

        RuleFor(command => command.ExpectedVersion).NotNull().GreaterThanOrEqualTo(0);
    }
}
