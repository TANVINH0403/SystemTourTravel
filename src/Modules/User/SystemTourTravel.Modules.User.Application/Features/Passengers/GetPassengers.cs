using SystemTourTravel.Modules.User.Application.Abstractions.Authentication;
using SystemTourTravel.Modules.User.Application.Abstractions.Passengers;
using SystemTourTravel.Modules.User.Application.Passengers;

namespace SystemTourTravel.Modules.User.Application.Features.Passengers;

public sealed record GetPassengersQuery(
    int Page,
    int PageSize) : IRequest<Result<PagedPassengerResponse>>;

public sealed class GetPassengersQueryValidator : AbstractValidator<GetPassengersQuery>
{
    public GetPassengersQueryValidator()
    {
        RuleFor(query => query.Page)
            .GreaterThan(0);

        RuleFor(query => query.PageSize)
            .InclusiveBetween(1, 100);
    }
}

public sealed class GetPassengersQueryHandler(
    ICurrentUserContext currentUserContext,
    IPassengerReadService passengerReadService)
    : IRequestHandler<GetPassengersQuery, Result<PagedPassengerResponse>>
{
    public async Task<Result<PagedPassengerResponse>> Handle(
        GetPassengersQuery query,
        CancellationToken cancellationToken)
    {
        if (currentUserContext.AccountId is not { } userId)
        {
            return Result<PagedPassengerResponse>.Failure(
                "CurrentUserUnavailable",
                "The current authenticated user is unavailable.");
        }

        var page = await passengerReadService.GetPageAsync(
            userId,
            query.Page,
            query.PageSize,
            cancellationToken);

        return Result<PagedPassengerResponse>.Success(page);
    }
}
