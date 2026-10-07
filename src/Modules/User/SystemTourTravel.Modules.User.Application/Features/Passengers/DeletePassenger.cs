using SystemTourTravel.Modules.User.Application.Abstractions.Authentication;
using SystemTourTravel.Modules.User.Application.Abstractions.Passengers;

namespace SystemTourTravel.Modules.User.Application.Features.Passengers;

public sealed record DeletePassengerCommand(Guid PassengerId) : IRequest<Result>;

public sealed class DeletePassengerCommandValidator : AbstractValidator<DeletePassengerCommand>
{
    public DeletePassengerCommandValidator()
    {
        RuleFor(command => command.PassengerId)
            .NotEmpty();
    }
}

public sealed class DeletePassengerCommandHandler(
    ICurrentUserContext currentUserContext,
    IPassengerWriter passengerWriter)
    : IRequestHandler<DeletePassengerCommand, Result>
{
    public async Task<Result> Handle(
        DeletePassengerCommand command,
        CancellationToken cancellationToken)
    {
        if (currentUserContext.AccountId is not { } userId)
        {
            return Result.Failure(
                "CurrentUserUnavailable",
                "The current authenticated user is unavailable.");
        }

        var writeResult = await passengerWriter.SoftDeleteAsync(
            userId,
            command.PassengerId,
            DateTime.UtcNow,
            cancellationToken);

        return writeResult.Status == PassengerWriteStatus.NotFound
            ? Result.Failure("PassengerNotFound", "Passenger was not found.")
            : Result.Success();
    }
}
