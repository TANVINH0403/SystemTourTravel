using System.Net.Sockets;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Options;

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
            using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            timeoutCts.CancelAfter(TimeSpan.FromSeconds(_options.TimeoutSeconds));

            using var tcpClient = new TcpClient();
            await tcpClient.ConnectAsync(_options.Host, _options.Port, timeoutCts.Token);

            return HealthCheckResult.Healthy("Redis endpoint is reachable.");
        }
        catch (Exception exception)
        {
            return HealthCheckResult.Unhealthy("Redis endpoint is not reachable.", exception);
        }
    }
}
