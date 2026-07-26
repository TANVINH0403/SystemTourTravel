using StackExchange.Redis;

namespace SystemTourTravel.Modules.Auth.Infrastructure.HealthChecks;

internal static class RedisConnectionConfiguration
{
    public static ConfigurationOptions Create(RedisOptions options)
    {
        var connectionString = string.IsNullOrWhiteSpace(options.ConnectionString)
            ? $"{options.Host}:{options.Port}"
            : options.ConnectionString;

        var configurationOptions = ConfigurationOptions.Parse(connectionString);
        configurationOptions.AbortOnConnectFail = false;
        configurationOptions.ConnectTimeout = options.TimeoutSeconds * 1000;
        configurationOptions.SyncTimeout = options.TimeoutSeconds * 1000;

        return configurationOptions;
    }
}
