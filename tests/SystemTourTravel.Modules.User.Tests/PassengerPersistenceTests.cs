using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using SystemTourTravel.Modules.User.Application.Abstractions.Passengers;
using SystemTourTravel.Modules.User.Application.Passengers;
using SystemTourTravel.Modules.User.Domain.Passengers;
using SystemTourTravel.Modules.User.Infrastructure.Persistence;
using Xunit;

namespace SystemTourTravel.Modules.User.Tests;

public sealed class PassengerPersistenceTests
{
    [Fact]
    public void Mapping_matches_existing_passengers_schema()
    {
        var options = new DbContextOptionsBuilder<UserDbContext>()
            .UseSqlite("Data Source=:memory:")
            .Options;
        using var context = new UserDbContext(options);
        var entity = context.Model.FindEntityType(typeof(Passenger))!;

        Assert.Equal("Passengers", entity.GetTableName());
        Assert.Equal("dbo", entity.GetSchema());
        Assert.Equal("PK_Passengers", entity.FindPrimaryKey()?.GetName());
        Assert.Equal(150, entity.FindProperty(nameof(Passenger.FullName))?.GetMaxLength());
        Assert.Equal("date", entity.FindProperty(nameof(Passenger.DateOfBirth))?.GetColumnType());
        Assert.Equal(30, entity.FindProperty(nameof(Passenger.IdentityNumber))?.GetMaxLength());
        Assert.False(entity.FindProperty(nameof(Passenger.IdentityNumber))?.IsUnicode());
        Assert.Equal(15, entity.FindProperty(nameof(Passenger.PhoneNumber))?.GetMaxLength());
        Assert.False(entity.FindProperty(nameof(Passenger.PhoneNumber))?.IsUnicode());
        Assert.Equal(50, entity.FindProperty(nameof(Passenger.Relationship))?.GetMaxLength());
        Assert.Equal("Created_At", entity.FindProperty(nameof(Passenger.CreatedAt))?.GetColumnName());
        Assert.Equal("Update_At", entity.FindProperty(nameof(Passenger.UpdatedAt))?.GetColumnName());
        Assert.Equal("Deleted_At", entity.FindProperty(nameof(Passenger.DeletedAt))?.GetColumnName());

        var index = Assert.Single(
            entity.GetIndexes(),
            item => item.GetDatabaseName() == "IX_Passengers_UserId_IsDeleted");
        Assert.Equal(
            new[] { nameof(Passenger.UserId), nameof(Passenger.IsDeleted) },
            index.Properties.Select(property => property.Name).ToArray());
    }

    [Fact]
    public async Task Writer_enforces_owner_and_active_record_for_update_and_delete()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<UserDbContext>()
            .UseSqlite(connection)
            .Options;
        await using var context = new UserDbContext(options);
        await context.Database.EnsureCreatedAsync();
        var writer = new PassengerWriter(context);
        var ownerId = Guid.NewGuid();
        var otherUserId = Guid.NewGuid();
        var today = new DateOnly(2026, 10, 7);
        var now = new DateTime(2026, 10, 7, 3, 0, 0, DateTimeKind.Utc);
        var input = new PassengerInput("Passenger", null, null, null, null, null);

        var created = await writer.CreateAsync(ownerId, input, today, now, CancellationToken.None);
        var passengerId = created.Passenger!.Id;
        var crossAccountUpdate = await writer.UpdateAsync(
            otherUserId, passengerId, input, today, now.AddMinutes(1), CancellationToken.None);
        var updated = await writer.UpdateAsync(
            ownerId,
            passengerId,
            input with { FullName = "Updated" },
            today,
            now.AddMinutes(1),
            CancellationToken.None);
        var crossAccountDelete = await writer.SoftDeleteAsync(
            otherUserId, passengerId, now.AddMinutes(2), CancellationToken.None);
        var deleted = await writer.SoftDeleteAsync(
            ownerId, passengerId, now.AddMinutes(2), CancellationToken.None);
        var repeatedDelete = await writer.SoftDeleteAsync(
            ownerId, passengerId, now.AddMinutes(3), CancellationToken.None);

        Assert.Equal(PassengerWriteStatus.Created, created.Status);
        Assert.Equal(PassengerWriteStatus.NotFound, crossAccountUpdate.Status);
        Assert.Equal(PassengerWriteStatus.Updated, updated.Status);
        Assert.Equal("Updated", updated.Passenger?.FullName);
        Assert.Equal(PassengerWriteStatus.NotFound, crossAccountDelete.Status);
        Assert.Equal(PassengerWriteStatus.Deleted, deleted.Status);
        Assert.Equal(PassengerWriteStatus.NotFound, repeatedDelete.Status);

        var stored = await context.Passengers.SingleAsync();
        Assert.True(stored.IsDeleted);
        Assert.Equal(stored.UpdatedAt, stored.DeletedAt);
    }
}
