using FluentValidation;

namespace SystemTourTravel.Modules.Auth.Application.Features.AccountManagement.GetAccount.GetAccounts;

public sealed class GetAccountsQueryValidator : AbstractValidator<GetAccountsQuery>
{
    public GetAccountsQueryValidator()
    {
        RuleFor(query => query.Search)
            .MaximumLength(255);

        RuleFor(query => query.RoleCode)
            .MaximumLength(50);

        RuleFor(query => query.Page)
            .GreaterThan(0);

        RuleFor(query => query.PageSize)
            .InclusiveBetween(1, 100);
    }
}
