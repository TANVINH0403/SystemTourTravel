using System.Net.Sockets;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Options;
using SystemTourTravel.Modules.Auth.Infrastructure.Emails;

namespace SystemTourTravel.Modules.Auth.Infrastructure.HealthChecks;

public sealed class SmtpHealthCheck(IOptions<SmtpEmailOptions> options) : IHealthCheck
{
    private readonly SmtpEmailOptions _options = options.Value;

    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        if (!_options.Enabled)
        {
            return HealthCheckResult.Healthy("SMTP is disabled.");
        }

        try
        {
            using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            timeoutCts.CancelAfter(TimeSpan.FromSeconds(_options.TimeoutSeconds));

            using var tcpClient = new TcpClient();
            await tcpClient.ConnectAsync(_options.Host, _options.Port, timeoutCts.Token);

            return HealthCheckResult.Healthy("SMTP endpoint is reachable.");
        }
        catch (Exception exception)
        {
            return HealthCheckResult.Unhealthy("SMTP endpoint is not reachable.", exception);
        }
    }
}
