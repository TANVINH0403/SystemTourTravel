using FluentValidation;

namespace SystemTourTravel.Modules.Auth.Application.Features.StaffManagement.GetStaffById;

public sealed class GetStaffByIdQueryValidator : AbstractValidator<GetStaffByIdQuery>
{
    public GetStaffByIdQueryValidator()
    {
        RuleFor(query => query.StaffId)
            .NotEmpty();
    }
}
