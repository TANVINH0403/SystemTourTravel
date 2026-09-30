using FluentValidation;

namespace SystemTourTravel.Modules.Auth.Application.Features.StaffManagement.GetStaffs;

public sealed class GetStaffsQueryValidator : AbstractValidator<GetStaffsQuery>
{
    public GetStaffsQueryValidator()
    {
        RuleFor(query => query.Search)
            .MaximumLength(255);

        RuleFor(query => query.Page)
            .GreaterThan(0);

        RuleFor(query => query.PageSize)
            .InclusiveBetween(1, 100);
    }
}
