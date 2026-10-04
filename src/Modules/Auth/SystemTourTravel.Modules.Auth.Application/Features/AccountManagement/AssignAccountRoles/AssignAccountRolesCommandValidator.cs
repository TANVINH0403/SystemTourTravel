
namespace SystemTourTravel.Modules.Auth.Application.Features.AccountManagement.AssignAccountRoles;

public sealed class AssignAccountRolesCommandValidator : AbstractValidator<AssignAccountRolesCommand>
{
    public AssignAccountRolesCommandValidator()
    {
        RuleFor(command => command.AccountId)
            .NotEmpty();

        RuleFor(command => command.RoleIds)
            .NotNull();

        RuleFor(command => command.ExpectedVersion).NotNull().GreaterThanOrEqualTo(0);
    }
}
