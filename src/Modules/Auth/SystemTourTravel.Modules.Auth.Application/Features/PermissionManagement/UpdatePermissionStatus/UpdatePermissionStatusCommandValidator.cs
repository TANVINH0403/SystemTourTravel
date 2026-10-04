
namespace SystemTourTravel.Modules.Auth.Application.Features.PermissionManagement.UpdatePermissionStatus;

public sealed class UpdatePermissionStatusCommandValidator : AbstractValidator<UpdatePermissionStatusCommand>
{
    public UpdatePermissionStatusCommandValidator()
    {
        RuleFor(command => command.PermissionId)
            .GreaterThan(0);

        RuleFor(command => command.IsActive)
            .NotNull();

        RuleFor(command => command.ExpectedVersion).NotNull().GreaterThanOrEqualTo(0);
    }
}
