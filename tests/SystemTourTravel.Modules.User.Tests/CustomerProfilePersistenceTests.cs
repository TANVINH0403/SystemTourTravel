using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using SystemTourTravel.Modules.User.Application.Abstractions.Profiles;
using SystemTourTravel.Modules.User.Domain.Profiles;
using SystemTourTravel.Modules.User.Infrastructure.Persistence;
using Xunit;

namespace SystemTourTravel.Modules.User.Tests;

public sealed class CustomerProfilePersistenceTests
{
    [Fact]
    public void Mapping_matches_existing_customer_profiles_schema()
    {
        var options = new DbContextOptionsBuilder<UserDbContext>()
            .UseSqlite("Data Source=:memory:")
            .Options;
        using var context = new UserDbContext(options);
        var entity = context.Model.FindEntityType(typeof(CustomerProfile))!;

        Assert.Equal("CustomerProfiles", entity.GetTableName());
        Assert.Equal("dbo", entity.GetSchema());
        Assert.Equal("PK_CustomerProfiles", entity.FindPrimaryKey()?.GetName());
        Assert.Equal(150, entity.FindProperty(nameof(CustomerProfile.FullName))?.GetMaxLength());
        Assert.Equal("date", entity.FindProperty(nameof(CustomerProfile.DateOfBirth))?.GetColumnType());
        Assert.Equal(500, entity.FindProperty(nameof(CustomerProfile.AvatarUrl))?.GetMaxLength());
        Assert.Equal(255, entity.FindProperty(nameof(CustomerProfile.Address))?.GetMaxLength());

        var identity = entity.FindProperty(nameof(CustomerProfile.IdentityNumber))!;
        Assert.Equal(30, identity.GetMaxLength());
        Assert.False(identity.IsUnicode());
        var index = Assert.Single(
            entity.GetIndexes(),
            item => item.GetDatabaseName() == "UQ_CustomerProfiles_IdentityNumber");
        Assert.True(index.IsUnique);
        Assert.Equal("[IdentityNumber] IS NOT NULL", index.GetFilter());
    }

    [Fact]
    public async Task Writer_creates_then_updates_profile_with_ef_core()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<UserDbContext>()
            .UseSqlite(connection)
            .Options;
        await using var context = new UserDbContext(options);
        await context.Database.EnsureCreatedAsync();
        var writer = new CustomerProfileWriter(context);
        var userId = Guid.NewGuid();
        var today = new DateOnly(2026, 10, 7);

        var created = await writer.UpsertAsync(
            userId,
            new CustomerProfileInput(" Customer ", null, null, null, " Address ", " ID123 "),
            today,
            CancellationToken.None);
        var updated = await writer.UpsertAsync(
            userId,
            new CustomerProfileInput("Updated", new DateOnly(1990, 1, 1), null, 2, null, null),
            today,
            CancellationToken.None);

        Assert.Equal(CustomerProfileWriteStatus.Created, created.Status);
        Assert.Equal("Customer", created.Profile?.FullName);
        Assert.Equal(CustomerProfileWriteStatus.Updated, updated.Status);
        Assert.Equal("Updated", updated.Profile?.FullName);
        Assert.Equal((byte?)2, updated.Profile?.Gender);
        Assert.Null(updated.Profile?.Address);
        Assert.Null(updated.Profile?.IdentityNumber);
        Assert.Equal(1, await context.CustomerProfiles.CountAsync());
    }
}
