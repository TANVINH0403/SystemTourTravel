using Microsoft.EntityFrameworkCore;
using SystemTourTravel.Modules.User.Application.Abstractions.Passengers;
using SystemTourTravel.Modules.User.Application.Passengers;
using SystemTourTravel.Modules.User.Domain.Passengers;

namespace SystemTourTravel.Modules.User.Infrastructure.Persistence;

public sealed class PassengerWriter(UserDbContext dbContext) : IPassengerWriter
{
    public async Task<PassengerWriteResult> CreateAsync(
        Guid userId,
        PassengerInput input,
        DateOnly utcToday,
        DateTime utcNow,
        CancellationToken cancellationToken)
    {
        var passenger = Passenger.Create(
            Guid.NewGuid(),
            userId,
            input.FullName,
            input.DateOfBirth,
            input.Gender,
            input.IdentityNumber,
            input.PhoneNumber,
            input.Relationship,
            utcToday,
            utcNow);

        dbContext.Passengers.Add(passenger);
        await dbContext.SaveChangesAsync(cancellationToken);

        return Success(PassengerWriteStatus.Created, passenger);
    }

    public async Task<PassengerWriteResult> UpdateAsync(
        Guid userId,
        Guid passengerId,
        PassengerInput input,
        DateOnly utcToday,
        DateTime utcNow,
        CancellationToken cancellationToken)
    {
        var passenger = await FindActivePassengerAsync(userId, passengerId, cancellationToken);
        if (passenger is null)
        {
            return NotFound();
        }

        passenger.Update(
            input.FullName,
            input.DateOfBirth,
            input.Gender,
            input.IdentityNumber,
            input.PhoneNumber,
            input.Relationship,
            utcToday,
            utcNow);

        await dbContext.SaveChangesAsync(cancellationToken);
        return Success(PassengerWriteStatus.Updated, passenger);
    }

    public async Task<PassengerWriteResult> SoftDeleteAsync(
        Guid userId,
        Guid passengerId,
        DateTime utcNow,
        CancellationToken cancellationToken)
    {
        var passenger = await FindActivePassengerAsync(userId, passengerId, cancellationToken);
        if (passenger is null)
        {
            return NotFound();
        }

        passenger.SoftDelete(utcNow);
        await dbContext.SaveChangesAsync(cancellationToken);
        return new PassengerWriteResult(PassengerWriteStatus.Deleted, null);
    }

    private Task<Passenger?> FindActivePassengerAsync(
        Guid userId,
        Guid passengerId,
        CancellationToken cancellationToken)
    {
        return dbContext.Passengers.SingleOrDefaultAsync(
            passenger => passenger.Id == passengerId
                && passenger.UserId == userId
                && !passenger.IsDeleted,
            cancellationToken);
    }

    private static PassengerWriteResult Success(PassengerWriteStatus status, Passenger passenger)
    {
        return new PassengerWriteResult(status, Map(passenger));
    }

    private static PassengerWriteResult NotFound()
    {
        return new PassengerWriteResult(PassengerWriteStatus.NotFound, null);
    }

    private static PassengerResponse Map(Passenger passenger)
    {
        return new PassengerResponse(
            passenger.Id,
            passenger.FullName,
            passenger.DateOfBirth,
            passenger.Gender,
            passenger.IdentityNumber,
            passenger.PhoneNumber,
            passenger.Relationship,
            AsUtc(passenger.CreatedAt),
            passenger.UpdatedAt is null ? null : AsUtc(passenger.UpdatedAt.Value));
    }

    private static DateTime AsUtc(DateTime value)
    {
        return DateTime.SpecifyKind(value, DateTimeKind.Utc);
    }
}
