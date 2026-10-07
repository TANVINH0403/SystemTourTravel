using SystemTourTravel.Modules.User.Application.Abstractions.Authentication;
using SystemTourTravel.Modules.User.Application.Abstractions.Passengers;
using SystemTourTravel.Modules.User.Application.Passengers;

namespace SystemTourTravel.Modules.User.Application.Features.Passengers;

public sealed record CreatePassengerCommand(PassengerInput Input)
    : IRequest<Result<PassengerResponse>>;

public sealed class CreatePassengerCommandValidator : AbstractValidator<CreatePassengerCommand>
{
    public CreatePassengerCommandValidator()
    {
        RuleFor(command => command.Input)
            .NotNull()
            .SetValidator(new PassengerInputValidator());
    }
}

public sealed class CreatePassengerCommandHandler(
    ICurrentUserContext currentUserContext,
    IPassengerWriter passengerWriter)
    : IRequestHandler<CreatePassengerCommand, Result<PassengerResponse>>
{
    public async Task<Result<PassengerResponse>> Handle(
        CreatePassengerCommand command,
        CancellationToken cancellationToken)
    {
        if (currentUserContext.AccountId is not { } userId)
        {
            return Result<PassengerResponse>.Failure(
                "CurrentUserUnavailable",
                "The current authenticated user is unavailable.");
        }

        var utcNow = DateTime.UtcNow;
        var writeResult = await passengerWriter.CreateAsync(
            userId,
            command.Input,
            DateOnly.FromDateTime(utcNow),
            utcNow,
            cancellationToken);

        var passenger = writeResult.Passenger
            ?? throw new InvalidOperationException("A successful passenger creation must return the saved passenger.");

        return Result<PassengerResponse>.Success(passenger);
    }
}
