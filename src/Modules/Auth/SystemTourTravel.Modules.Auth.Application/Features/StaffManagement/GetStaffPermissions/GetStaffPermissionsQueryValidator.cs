using FluentValidation;

namespace SystemTourTravel.Modules.Auth.Application.Features.StaffManagement.GetStaffPermissions;

public sealed class GetStaffPermissionsQueryValidator : AbstractValidator<GetStaffPermissionsQuery>
{
    public GetStaffPermissionsQueryValidator()
    {
        RuleFor(query => query.StaffId)
            .NotEmpty();
    }
}
