using SystemTourTravel.Modules.User.Application.Abstractions.Authentication;
using SystemTourTravel.Modules.User.Application.Abstractions.Passengers;
using SystemTourTravel.Modules.User.Application.Passengers;

namespace SystemTourTravel.Modules.User.Application.Features.Passengers;

public sealed record UpdatePassengerCommand(
    Guid PassengerId,
    PassengerInput Input) : IRequest<Result<PassengerResponse>>;

public sealed class UpdatePassengerCommandValidator : AbstractValidator<UpdatePassengerCommand>
{
    public UpdatePassengerCommandValidator()
    {
        RuleFor(command => command.PassengerId)
            .NotEmpty();

        RuleFor(command => command.Input)
            .NotNull()
            .SetValidator(new PassengerInputValidator());
    }
}

public sealed class UpdatePassengerCommandHandler(
    ICurrentUserContext currentUserContext,
    IPassengerWriter passengerWriter)
    : IRequestHandler<UpdatePassengerCommand, Result<PassengerResponse>>
{
    public async Task<Result<PassengerResponse>> Handle(
        UpdatePassengerCommand command,
        CancellationToken cancellationToken)
    {
        if (currentUserContext.AccountId is not { } userId)
        {
            return Result<PassengerResponse>.Failure(
                "CurrentUserUnavailable",
                "The current authenticated user is unavailable.");
        }

        var utcNow = DateTime.UtcNow;
        var writeResult = await passengerWriter.UpdateAsync(
            userId,
            command.PassengerId,
            command.Input,
            DateOnly.FromDateTime(utcNow),
            utcNow,
            cancellationToken);

        return writeResult.Status == PassengerWriteStatus.NotFound
            ? Result<PassengerResponse>.Failure("PassengerNotFound", "Passenger was not found.")
            : Result<PassengerResponse>.Success(
                writeResult.Passenger
                ?? throw new InvalidOperationException("A successful passenger update must return the saved passenger."));
    }
}
