using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Options;
using StackExchange.Redis;

namespace SystemTourTravel.Modules.Auth.Infrastructure.HealthChecks;

public sealed class RedisTcpHealthCheck(IOptions<RedisOptions> options) : IHealthCheck
{
    private readonly RedisOptions _options = options.Value;

    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        if (!_options.Enabled)
        {
            return HealthCheckResult.Healthy("Redis is disabled.");
        }

        try
        {
            using var connection = await ConnectionMultiplexer.ConnectAsync(
                RedisConnectionConfiguration.Create(_options));
            await connection.GetDatabase().PingAsync();

            return HealthCheckResult.Healthy("Redis endpoint is reachable.");
        }
        catch (Exception exception)
        {
            return HealthCheckResult.Unhealthy("Redis endpoint is not reachable.", exception);
        }
    }
}
