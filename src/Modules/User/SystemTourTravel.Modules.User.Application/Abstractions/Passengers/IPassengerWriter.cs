using SystemTourTravel.Modules.User.Application.Passengers;

namespace SystemTourTravel.Modules.User.Application.Abstractions.Passengers;

public interface IPassengerWriter
{
    Task<PassengerWriteResult> CreateAsync(
        Guid userId,
        PassengerInput input,
        DateOnly utcToday,
        DateTime utcNow,
        CancellationToken cancellationToken);

    Task<PassengerWriteResult> UpdateAsync(
        Guid userId,
        Guid passengerId,
        PassengerInput input,
        DateOnly utcToday,
        DateTime utcNow,
        CancellationToken cancellationToken);

    Task<PassengerWriteResult> SoftDeleteAsync(
        Guid userId,
        Guid passengerId,
        DateTime utcNow,
        CancellationToken cancellationToken);
}

public sealed record PassengerWriteResult(
    PassengerWriteStatus Status,
    PassengerResponse? Passenger);

public enum PassengerWriteStatus
{
    Created,
    Updated,
    Deleted,
    NotFound
}
