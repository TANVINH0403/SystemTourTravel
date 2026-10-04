using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Monitoring;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Authentication;
using SystemTourTravel.Modules.Auth.Application.Features.GoogleLogin;
using SystemTourTravel.Modules.Auth.Application.Features.PasswordRecovery.ChangePassword;
using SystemTourTravel.Modules.Auth.Application.Features.PasswordRecovery.ResetPassword;
using SystemTourTravel.Modules.Auth.Application.Features.RefreshAccessToken;
using SystemTourTravel.Modules.Auth.Domain.Accounts;
using SystemTourTravel.Modules.Auth.Infrastructure.Authentication;
using SystemTourTravel.Modules.Auth.Infrastructure.Authorization;
using SystemTourTravel.Modules.Auth.Infrastructure;
using SystemTourTravel.Modules.Auth.Infrastructure.Otp;
using SystemTourTravel.Modules.Auth.Infrastructure.Passwords;
using SystemTourTravel.Modules.Auth.Infrastructure.Persistence;
using SystemTourTravel.Modules.Auth.Infrastructure.Persistence.Repositories.AccessControl;
using SystemTourTravel.Modules.Auth.Infrastructure.Persistence.Repositories.Authentication;
using SystemTourTravel.Modules.Auth.Infrastructure.Persistence.Repositories.Otp;
using SystemTourTravel.Modules.Auth.Infrastructure.Persistence.Repositories.Accounts;
using Xunit;

namespace SystemTourTravel.Modules.Auth.Tests;

public sealed class AuthSessionSecurityTests
{
    [Fact]
    public async Task ChangePassword_RevokesActiveRefreshTokens()
    {
        await using var connection = await OpenDatabaseAsync();
        await using var db = new AuthDbContext(Options(connection));
        var hasher = new BcryptPasswordHasher();
        var account = Account.RegisterWithPassword("change@example.com", hasher.Hash("old-password"), null, DateTime.UtcNow);
        account.ConfirmEmail(DateTime.UtcNow);
        db.Accounts.Add(account);
        db.RefreshTokens.Add(RefreshToken.Create(account.Id, "first-hash", "first-jwt", DateTime.UtcNow.AddDays(1), DateTime.UtcNow));
        db.RefreshTokens.Add(RefreshToken.Create(account.Id, "second-hash", "second-jwt", DateTime.UtcNow.AddDays(1), DateTime.UtcNow));
        await db.SaveChangesAsync();

        var handler = new ChangePasswordCommandHandler(
            new AccountRepository(db), db, hasher, new RefreshTokenRepository(db));
        var result = await handler.Handle(
            new ChangePasswordCommand(account.Id, "old-password", "new-password", "new-password"),
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.All(await db.RefreshTokens.ToArrayAsync(), token => Assert.True(token.IsRevoked));
        Assert.True(hasher.Verify("new-password", account.PasswordHash!));
    }

    [Fact]
    public async Task ResetPassword_ConsumesOtpAndRevokesRefreshTokens()
    {
        await using var connection = await OpenDatabaseAsync();
        await using var db = new AuthDbContext(Options(connection));
        var hasher = new BcryptPasswordHasher();
        var otpHasher = new Sha256OtpHasher();
        var account = Account.RegisterWithPassword("reset@example.com", hasher.Hash("old-password"), null, DateTime.UtcNow);
        account.ConfirmEmail(DateTime.UtcNow);
        db.Accounts.Add(account);
        db.AccountOtps.Add(AccountOtp.CreateResetPasswordOtp(
            account.Id, account.Email, otpHasher.Hash("123456"), DateTime.UtcNow.AddMinutes(10), DateTime.UtcNow));
        db.RefreshTokens.Add(RefreshToken.Create(account.Id, "reset-hash", "reset-jwt", DateTime.UtcNow.AddDays(1), DateTime.UtcNow));
        await db.SaveChangesAsync();

        var handler = new ResetPasswordCommandHandler(
            new AccountRepository(db), new AccountOtpRepository(db), db,
            otpHasher, hasher, new NoopAuthMonitoringService(), new RefreshTokenRepository(db));
        var result = await handler.Handle(
            new ResetPasswordCommand(account.Email, "123456", "new-password", "new-password"),
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.NotNull((await db.AccountOtps.SingleAsync()).UsedAt);
        Assert.True((await db.RefreshTokens.SingleAsync()).IsRevoked);
        Assert.True(hasher.Verify("new-password", account.PasswordHash!));
    }

    [Fact]
    public async Task GoogleOnlyAccount_CanRefreshItsToken()
    {
        await using var connection = await OpenDatabaseAsync();
        await using var db = new AuthDbContext(Options(connection));
        var account = Account.RegisterExternal("google@example.com", null, DateTime.UtcNow);
        var jwtOptions = Microsoft.Extensions.Options.Options.Create(new JwtOptions
        {
            Issuer = "test",
            Audience = "test",
            SecretKey = "test-secret-with-at-least-32-characters",
            AccessTokenExpirationMinutes = 15,
            RefreshTokenExpirationDays = 7
        });
        var refreshGenerator = new RefreshTokenGenerator(jwtOptions);
        db.Accounts.Add(account);
        db.RefreshTokens.Add(RefreshToken.Create(
            account.Id, refreshGenerator.Hash("original-token"), "original-jwt", DateTime.UtcNow.AddDays(1), DateTime.UtcNow));
        await db.SaveChangesAsync();

        var handler = new RefreshAccessTokenCommandHandler(
            new AccountRepository(db), new AccountRoleRepository(db), new RefreshTokenRepository(db), db,
            new JwtTokenGenerator(jwtOptions), refreshGenerator, new AccountPermissionRepository(db));
        var result = await handler.Handle(
            new RefreshAccessTokenCommand("original-token"), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(2, await db.RefreshTokens.CountAsync());
        Assert.Equal(account.Version.ToString(), new JwtSecurityTokenHandler()
            .ReadJwtToken(result.Value!.AccessToken)
            .Claims.Single(claim => claim.Type == JwtTokenGenerator.AccountVersionClaim).Value);
    }

    [Fact]
    public async Task NewGoogleAccount_ReceivesCustomerRoleInFirstToken()
    {
        await using var connection = await OpenDatabaseAsync();
        await using var db = new AuthDbContext(Options(connection));
        db.Roles.Add(Role.Create("CUSTOMER", "Customer", null));
        await db.SaveChangesAsync();
        var jwtOptions = Microsoft.Extensions.Options.Options.Create(new JwtOptions
        {
            Issuer = "test",
            Audience = "test",
            SecretKey = "test-secret-with-at-least-32-characters"
        });
        var refreshGenerator = new RefreshTokenGenerator(jwtOptions);
        var handler = new GoogleLoginCommandHandler(
            new AccountRepository(db), new RoleRepository(db), new AccountRoleRepository(db),
            new ExternalLoginRepository(db), new RefreshTokenRepository(db), db,
            new FakeGoogleIdentityVerifier(), new JwtTokenGenerator(jwtOptions), refreshGenerator,
            new NoopAuthMonitoringService(), new AccountPermissionRepository(db));

        var result = await handler.Handle(new GoogleLoginCommand("valid-id-token"), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Contains("CUSTOMER", result.Value!.Roles);
        Assert.Contains(new JwtSecurityTokenHandler().ReadJwtToken(result.Value.AccessToken).Claims,
            claim => claim.Value == "CUSTOMER");
    }

    [Fact]
    public async Task PermissionAuthorization_RejectsPreviouslyIssuedClaimAfterDeactivation()
    {
        await using var connection = await OpenDatabaseAsync();
        await using var db = new AuthDbContext(Options(connection));
        var account = Account.RegisterExternal("permission@example.com", null, DateTime.UtcNow);
        var role = Role.Create("OPERATOR", "Operator", null);
        var permission = Permission.Create("TOUR_TEST", "Test tours", "TOUR", null);
        db.Accounts.Add(account);
        db.Roles.Add(role);
        db.Permissions.Add(permission);
        await db.SaveChangesAsync();
        db.AccountRoles.Add(AccountRole.Create(account.Id, role.Id, DateTime.UtcNow));
        db.RolePermissions.Add(RolePermission.Create(role.Id, permission.Id, DateTime.UtcNow));
        await db.SaveChangesAsync();

        var handler = new PermissionAuthorizationHandler(
            new AccountRoleRepository(db), new AccountPermissionRepository(db));
        var principal = new ClaimsPrincipal(new ClaimsIdentity(
            [new Claim(ClaimTypes.NameIdentifier, account.Id.ToString()), new Claim("permission", permission.Code)],
            "test"));
        var requirement = new PermissionRequirement(permission.Code);
        var before = new AuthorizationHandlerContext([requirement], principal, null);
        await handler.HandleAsync(before);
        Assert.True(before.HasSucceeded);

        permission.Deactivate();
        await db.SaveChangesAsync();
        var after = new AuthorizationHandlerContext([requirement], principal, null);
        await handler.HandleAsync(after);
        Assert.False(after.HasSucceeded);
    }

    [Fact]
    public void ProductionConfiguration_RejectsUnencryptedSqlConnection()
    {
        var configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["ConnectionStrings:DefaultConnection"] = "Server=localhost;Database=Auth;Encrypt=False;TrustServerCertificate=True"
        }).Build();

        var exception = Assert.Throws<InvalidOperationException>(() =>
            new ServiceCollection().AddAuthModule(configuration, new TestHostEnvironment()));

        Assert.Contains("SQL Server must use encrypted connections", exception.Message);
    }

    [Fact]
    public void ProductionConfiguration_RejectsPlaceholderJwtSecret()
    {
        var configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["ConnectionStrings:DefaultConnection"] = "Server=localhost;Database=Auth;Encrypt=True;TrustServerCertificate=False",
            ["Jwt:Issuer"] = "test",
            ["Jwt:Audience"] = "test",
            ["Jwt:SecretKey"] = "CHANGE_ME_DEVELOPMENT_ONLY_SECRET_12345"
        }).Build();

        var exception = Assert.Throws<InvalidOperationException>(() =>
            new ServiceCollection().AddAuthModule(configuration, new TestHostEnvironment()));

        Assert.Contains("production JWT secret key", exception.Message);
    }

    private static DbContextOptions<AuthDbContext> Options(SqliteConnection connection) =>
        new DbContextOptionsBuilder<AuthDbContext>().UseSqlite(connection).Options;

    private static async Task<SqliteConnection> OpenDatabaseAsync()
    {
        var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        await using var db = new AuthDbContext(Options(connection));
        await db.Database.EnsureCreatedAsync();
        return connection;
    }

    private sealed class NoopAuthMonitoringService : IAuthMonitoringService
    {
        public void RecordLoginFailure(string? email, string reason) { }
        public void RecordSuspiciousLogin(string? email, string reason) { }
        public void RecordOtpRequested(string email, string purpose) { }
    }

    private sealed class FakeGoogleIdentityVerifier : IGoogleIdentityVerifier
    {
        public Task<GoogleIdentity?> VerifyAsync(string idToken, CancellationToken cancellationToken) =>
            Task.FromResult<GoogleIdentity?>(new GoogleIdentity("google-subject", "customer@gmail.com", true));
    }

    private sealed class TestHostEnvironment : IHostEnvironment
    {
        public string EnvironmentName { get; set; } = Environments.Production;
        public string ApplicationName { get; set; } = "AuthTests";
        public string ContentRootPath { get; set; } = AppContext.BaseDirectory;
        public IFileProvider ContentRootFileProvider { get; set; } = new NullFileProvider();
    }
}
