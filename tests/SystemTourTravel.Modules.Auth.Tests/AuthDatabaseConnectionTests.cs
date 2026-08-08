using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using SystemTourTravel.Modules.Auth.Infrastructure.Persistence;
using Xunit;

namespace SystemTourTravel.Modules.Auth.Tests;

public sealed class AuthDatabaseConnectionTests
{
    [Fact]
    public async Task AuthDbContext_CanConnect_ToConfiguredDatabase()
    {
        var connectionString = GetConnectionString();
        var options = new DbContextOptionsBuilder<AuthDbContext>()
            .UseSqlServer(connectionString)
            .Options;

        await using var dbContext = new AuthDbContext(options);
        var connection = dbContext.Database.GetDbConnection();

        Exception? connectionException = null;

        try
        {
            await dbContext.Database.OpenConnectionAsync();
        }
        catch (Exception exception)
        {
            connectionException = exception;
        }
        finally
        {
            await dbContext.Database.CloseConnectionAsync();
        }

        var rootCause = connectionException?.GetBaseException();

        Assert.True(
            connectionException is null,
            $"Cannot connect to database '{connection.Database}' on server '{connection.DataSource}'. {rootCause?.Message ?? connectionException?.Message}");
    }

    private static string GetConnectionString()
    {
        var environmentConnectionString = Environment.GetEnvironmentVariable("SYSTEM_TOUR_TRAVEL_TEST_CONNECTION");

        if (!string.IsNullOrWhiteSpace(environmentConnectionString))
        {
            return environmentConnectionString;
        }

        var repositoryRoot = FindRepositoryRoot();
        var appsettingsPath = Path.Combine(
            repositoryRoot,
            "src",
            "SystemTourTravel.Api",
            "appsettings.Development.json");

        using var document = JsonDocument.Parse(File.ReadAllText(appsettingsPath));

        if (document.RootElement.TryGetProperty("ConnectionStrings", out var connectionStrings)
            && connectionStrings.TryGetProperty("DefaultConnection", out var defaultConnection)
            && !string.IsNullOrWhiteSpace(defaultConnection.GetString()))
        {
            return defaultConnection.GetString()!;
        }

        throw new InvalidOperationException("Connection string 'DefaultConnection' was not found.");
    }

    private static string FindRepositoryRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);

        while (directory is not null)
        {
            if (File.Exists(Path.Combine(directory.FullName, "SystemTourTravel.sln")))
            {
                return directory.FullName;
            }

            directory = directory.Parent;
        }

        throw new InvalidOperationException("Cannot find repository root containing SystemTourTravel.sln.");
    }
}
