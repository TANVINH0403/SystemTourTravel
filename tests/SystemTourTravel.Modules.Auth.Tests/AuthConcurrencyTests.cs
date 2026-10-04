using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using SystemTourTravel.Modules.Auth.Domain.Accounts;
using SystemTourTravel.Modules.Auth.Infrastructure.Persistence;
using SystemTourTravel.Modules.Auth.Infrastructure.Persistence.Repositories.Otp;
using Xunit;

namespace SystemTourTravel.Modules.Auth.Tests;

public sealed class AuthConcurrencyTests
{
    [Fact]
    public async Task RefreshToken_CanBeRotatedOnlyOnce()
    {
        await using var connection = await CreateDatabaseAsync();
        var options = Options(connection);
        var now = DateTime.UtcNow;

        await using (var setup = new AuthDbContext(options))
        {
            var account = ActiveAccount(now);
            setup.Accounts.Add(account);
            setup.RefreshTokens.Add(RefreshToken.Create(account.Id, "original", "jwt-1", now.AddDays(1), now));
            await setup.SaveChangesAsync();
        }

        await using var first = new AuthDbContext(options);
        await using var second = new AuthDbContext(options);
        var firstToken = await first.RefreshTokens.SingleAsync();
        var secondToken = await second.RefreshTokens.SingleAsync();

        firstToken.MarkUsed("replacement-1");
        first.RefreshTokens.Add(RefreshToken.Create(firstToken.AccountId, "replacement-1", "jwt-2", now.AddDays(1), now));
        secondToken.MarkUsed("replacement-2");
        second.RefreshTokens.Add(RefreshToken.Create(secondToken.AccountId, "replacement-2", "jwt-3", now.AddDays(1), now));

        Assert.True(await first.TrySaveChangesAsync(CancellationToken.None));
        Assert.False(await second.TrySaveChangesAsync(CancellationToken.None));

        await using var verify = new AuthDbContext(options);
        Assert.Equal(2, await verify.RefreshTokens.CountAsync());
        Assert.True((await verify.RefreshTokens.SingleAsync(token => token.TokenHash == "original")).IsUsed);
        Assert.False(await verify.RefreshTokens.AnyAsync(token => token.TokenHash == "replacement-2"));
    }

    [Fact]
    public async Task Otp_CanBeConsumedOnlyOnce()
    {
        await using var connection = await CreateDatabaseAsync();
        var options = Options(connection);
        var now = DateTime.UtcNow;

        await using (var setup = new AuthDbContext(options))
        {
            var account = ActiveAccount(now);
            setup.Accounts.Add(account);
            setup.AccountOtps.Add(AccountOtp.CreateResetPasswordOtp(account.Id, account.Email, "hash", now.AddMinutes(10), now));
            await setup.SaveChangesAsync();
        }

        await using var first = new AuthDbContext(options);
        await using var second = new AuthDbContext(options);
        var firstOtp = await first.AccountOtps.SingleAsync();
        var secondOtp = await second.AccountOtps.SingleAsync();

        firstOtp.MarkUsed(now.AddMinutes(1));
        secondOtp.MarkUsed(now.AddMinutes(2));

        Assert.True(await first.TrySaveChangesAsync(CancellationToken.None));
        Assert.False(await second.TrySaveChangesAsync(CancellationToken.None));

        await using var verify = new AuthDbContext(options);
        Assert.Equal(now.AddMinutes(1), (await verify.AccountOtps.SingleAsync()).UsedAt);
    }

    [Fact]
    public async Task Otp_ConcurrentFailedAttemptsDoNotOverwriteOneAnother()
    {
        await using var connection = await CreateDatabaseAsync();
        var options = Options(connection);
        var now = DateTime.UtcNow;

        await using (var setup = new AuthDbContext(options))
        {
            var account = ActiveAccount(now);
            setup.Accounts.Add(account);
            setup.AccountOtps.Add(AccountOtp.CreateRegisterOtp(account.Id, account.Email, "hash", now.AddMinutes(10), now));
            await setup.SaveChangesAsync();
        }

        await using var first = new AuthDbContext(options);
        await using var second = new AuthDbContext(options);
        var firstOtp = await first.AccountOtps.SingleAsync();
        var secondOtp = await second.AccountOtps.SingleAsync();

        await new AccountOtpRepository(first).IncreaseAttemptAsync(firstOtp, CancellationToken.None);
        await new AccountOtpRepository(second).IncreaseAttemptAsync(secondOtp, CancellationToken.None);

        await using var verify = new AuthDbContext(options);
        Assert.Equal(2, (await verify.AccountOtps.SingleAsync()).AttemptCount);
    }

    [Fact]
    public async Task Account_SecondEditOfSameVersionIsRejected()
    {
        await using var connection = await CreateDatabaseAsync();
        var options = Options(connection);
        var now = DateTime.UtcNow;

        await using (var setup = new AuthDbContext(options))
        {
            setup.Accounts.Add(ActiveAccount(now));
            await setup.SaveChangesAsync();
        }

        await using var first = new AuthDbContext(options);
        await using var second = new AuthDbContext(options);
        var firstAccount = await first.Accounts.SingleAsync();
        var secondAccount = await second.Accounts.SingleAsync();
        Assert.Equal(firstAccount.Version, secondAccount.Version);

        firstAccount.Lock(now.AddMinutes(1));
        secondAccount.Lock(now.AddMinutes(2));

        Assert.True(await first.TrySaveChangesAsync(CancellationToken.None));
        Assert.False(await second.TrySaveChangesAsync(CancellationToken.None));

        await using var verify = new AuthDbContext(options);
        Assert.Equal(firstAccount.Version, (await verify.Accounts.SingleAsync()).Version);
    }

    [Fact]
    public async Task Role_SecondEditOfSameVersionIsRejected()
    {
        await using var connection = await CreateDatabaseAsync();
        var options = Options(connection);

        await using (var setup = new AuthDbContext(options))
        {
            setup.Roles.Add(Role.Create("TOUR_TEST", "Tour", null));
            await setup.SaveChangesAsync();
        }

        await using var first = new AuthDbContext(options);
        await using var second = new AuthDbContext(options);
        (await first.Roles.SingleAsync()).Update("First", null);
        (await second.Roles.SingleAsync()).Update("Second", null);
        Assert.True(await first.TrySaveChangesAsync(CancellationToken.None));
        Assert.False(await second.TrySaveChangesAsync(CancellationToken.None));

        await using var verify = new AuthDbContext(options);
        Assert.Equal("First", (await verify.Roles.SingleAsync()).RoleName);
    }

    [Fact]
    public async Task Permission_SecondEditOfSameVersionIsRejected()
    {
        await using var connection = await CreateDatabaseAsync();
        var options = Options(connection);

        await using (var setup = new AuthDbContext(options))
        {
            setup.Permissions.Add(Permission.Create("TOUR_TEST", "Tour", "TOUR", null));
            await setup.SaveChangesAsync();
        }

        await using var first = new AuthDbContext(options);
        await using var second = new AuthDbContext(options);
        (await first.Permissions.SingleAsync()).Update("First", "TOUR", null);
        (await second.Permissions.SingleAsync()).Update("Second", "TOUR", null);

        Assert.True(await first.TrySaveChangesAsync(CancellationToken.None));
        Assert.False(await second.TrySaveChangesAsync(CancellationToken.None));

        await using var verify = new AuthDbContext(options);
        Assert.Equal("First", (await verify.Permissions.SingleAsync()).Name);
    }

    [Fact]
    public async Task RolePermissionChange_RollsBackWhenRoleVersionIsStale()
    {
        await using var connection = await CreateDatabaseAsync();
        var options = Options(connection);
        var now = DateTime.UtcNow;

        await using (var setup = new AuthDbContext(options))
        {
            setup.Roles.Add(Role.Create("TOUR_TEST", "Tour", null));
            setup.Permissions.Add(Permission.Create("TOUR_READ", "Read", "TOUR", null));
            setup.Permissions.Add(Permission.Create("TOUR_MANAGE", "Manage", "TOUR", null));
            await setup.SaveChangesAsync();
        }

        await using var first = new AuthDbContext(options);
        await using var second = new AuthDbContext(options);
        var firstRole = await first.Roles.SingleAsync();
        var secondRole = await second.Roles.SingleAsync();
        var permissions = await first.Permissions.OrderBy(permission => permission.Id).ToArrayAsync();

        firstRole.AdvanceVersion();
        first.RolePermissions.Add(RolePermission.Create(firstRole.Id, permissions[0].Id, now));
        secondRole.AdvanceVersion();
        second.RolePermissions.Add(RolePermission.Create(secondRole.Id, permissions[1].Id, now));

        Assert.True(await first.TrySaveChangesAsync(CancellationToken.None));
        Assert.False(await second.TrySaveChangesAsync(CancellationToken.None));

        await using var verify = new AuthDbContext(options);
        var assignments = await verify.RolePermissions.ToArrayAsync();
        Assert.Single(assignments);
        Assert.Equal(permissions[0].Id, assignments[0].PermissionId);
    }

    private static Account ActiveAccount(DateTime now)
    {
        var account = Account.RegisterWithPassword("demo@staff.tourtravel", "hash", null, now);
        account.ConfirmEmail(now);
        return account;
    }

    private static DbContextOptions<AuthDbContext> Options(SqliteConnection connection)
    {
        return new DbContextOptionsBuilder<AuthDbContext>().UseSqlite(connection).Options;
    }

    private static async Task<SqliteConnection> CreateDatabaseAsync()
    {
        var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        await using var context = new AuthDbContext(Options(connection));
        await context.Database.EnsureCreatedAsync();
        return connection;
    }
}
