using SystemTourTravel.Modules.User.Application.Passengers;

namespace SystemTourTravel.Modules.User.Application.Abstractions.Passengers;

public interface IPassengerReadService
{
    Task<PagedPassengerResponse> GetPageAsync(
        Guid userId,
        int page,
        int pageSize,
        CancellationToken cancellationToken);

    Task<PassengerResponse?> GetByIdAsync(
        Guid userId,
        Guid passengerId,
        CancellationToken cancellationToken);
}
