using Microsoft.Extensions.Logging;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Monitoring;

namespace SystemTourTravel.Modules.Auth.Infrastructure.Monitoring;

public sealed class LoggingAuthMonitoringService(ILogger<LoggingAuthMonitoringService> logger)
    : IAuthMonitoringService
{
    public void RecordLoginFailure(string? email, string reason)
    {
        logger.LogWarning(
            "Auth monitoring: login failure. Email={Email}; Reason={Reason}",
            email,
            reason);
    }

    public void RecordSuspiciousLogin(string? email, string reason)
    {
        logger.LogWarning(
            "Auth monitoring: suspicious login. Email={Email}; Reason={Reason}",
            email,
            reason);
    }

    public void RecordOtpRequested(string email, string purpose)
    {
        logger.LogInformation(
            "Auth monitoring: OTP requested. Email={Email}; Purpose={Purpose}",
            email,
            purpose);
    }
}
