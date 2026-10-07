using SystemTourTravel.Modules.User.Application.Abstractions.Authentication;
using SystemTourTravel.Modules.User.Application.Abstractions.Passengers;
using SystemTourTravel.Modules.User.Application.Passengers;

namespace SystemTourTravel.Modules.User.Application.Features.Passengers;

public sealed record GetPassengerByIdQuery(Guid PassengerId)
    : IRequest<Result<PassengerResponse>>;

public sealed class GetPassengerByIdQueryValidator : AbstractValidator<GetPassengerByIdQuery>
{
    public GetPassengerByIdQueryValidator()
    {
        RuleFor(query => query.PassengerId)
            .NotEmpty();
    }
}

public sealed class GetPassengerByIdQueryHandler(
    ICurrentUserContext currentUserContext,
    IPassengerReadService passengerReadService)
    : IRequestHandler<GetPassengerByIdQuery, Result<PassengerResponse>>
{
    public async Task<Result<PassengerResponse>> Handle(
        GetPassengerByIdQuery query,
        CancellationToken cancellationToken)
    {
        if (currentUserContext.AccountId is not { } userId)
        {
            return Result<PassengerResponse>.Failure(
                "CurrentUserUnavailable",
                "The current authenticated user is unavailable.");
        }

        var passenger = await passengerReadService.GetByIdAsync(
            userId,
            query.PassengerId,
            cancellationToken);

        return passenger is null
            ? Result<PassengerResponse>.Failure("PassengerNotFound", "Passenger was not found.")
            : Result<PassengerResponse>.Success(passenger);
    }
}
