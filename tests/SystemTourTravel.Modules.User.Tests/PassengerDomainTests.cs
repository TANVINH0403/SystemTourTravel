using SystemTourTravel.Modules.User.Domain.Passengers;
using Xunit;

namespace SystemTourTravel.Modules.User.Tests;

public sealed class PassengerDomainTests
{
    private static readonly DateOnly Today = new(2026, 10, 7);
    private static readonly DateTime Now = new(2026, 10, 7, 3, 4, 5, 678, DateTimeKind.Utc);

    [Fact]
    public void Create_normalizes_values_and_uses_utc_second_precision()
    {
        var passenger = CreatePassenger();

        Assert.Equal("Nguyen Van A", passenger.FullName);
        Assert.Equal("ID123", passenger.IdentityNumber);
        Assert.Equal("+84123456789", passenger.PhoneNumber);
        Assert.Null(passenger.Relationship);
        Assert.Equal(new DateTime(2026, 10, 7, 3, 4, 5, DateTimeKind.Utc), passenger.CreatedAt);
        Assert.False(passenger.IsDeleted);
    }

    [Fact]
    public void Create_rejects_schema_violations()
    {
        Assert.Throws<ArgumentException>(() => Passenger.Create(
            Guid.NewGuid(), Guid.NewGuid(), "Passenger", Today.AddDays(1), null, null, null, null, Today, Now));
        Assert.Throws<ArgumentOutOfRangeException>(() => Passenger.Create(
            Guid.NewGuid(), Guid.NewGuid(), "Passenger", null, 3, null, null, null, Today, Now));
        Assert.Throws<ArgumentException>(() => Passenger.Create(
            Guid.NewGuid(), Guid.NewGuid(), "Passenger", null, null, "SỐ-123", null, null, Today, Now));
        Assert.Throws<ArgumentException>(() => Passenger.Create(
            Guid.NewGuid(), Guid.NewGuid(), "Passenger", null, null, null, null, null, Today, DateTime.Now));
    }

    [Fact]
    public void Update_and_soft_delete_set_audit_fields_and_block_later_changes()
    {
        var passenger = CreatePassenger();
        var updatedAt = Now.AddMinutes(1);
        var deletedAt = Now.AddMinutes(2);

        passenger.Update("Updated", null, 2, null, null, "Family", Today, updatedAt);
        passenger.SoftDelete(deletedAt);

        Assert.Equal("Updated", passenger.FullName);
        Assert.Equal((byte?)2, passenger.Gender);
        Assert.True(passenger.IsDeleted);
        Assert.Equal(deletedAt.AddTicks(-(deletedAt.Ticks % TimeSpan.TicksPerSecond)), passenger.UpdatedAt);
        Assert.Equal(passenger.UpdatedAt, passenger.DeletedAt);
        Assert.Throws<InvalidOperationException>(() => passenger.Update(
            "Again", null, null, null, null, null, Today, deletedAt.AddMinutes(1)));
        Assert.Throws<InvalidOperationException>(() => passenger.SoftDelete(deletedAt.AddMinutes(1)));
    }

    private static Passenger CreatePassenger()
    {
        return Passenger.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            "  Nguyen Van A  ",
            new DateOnly(1990, 1, 1),
            1,
            "  ID123  ",
            "  +84123456789  ",
            " ",
            Today,
            Now);
    }
}
