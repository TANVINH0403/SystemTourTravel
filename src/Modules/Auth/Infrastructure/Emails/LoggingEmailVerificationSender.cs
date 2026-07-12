using Microsoft.Extensions.Logging;
using SystemTourTravel.Modules.Auth.Application.Abstractions;

namespace SystemTourTravel.Modules.Auth.Infrastructure.Emails;

public sealed class LoggingEmailVerificationSender(
    ILogger<LoggingEmailVerificationSender> logger)
    : IEmailVerificationSender
{
    public Task SendRegisterOtpAsync(string email, string otpCode, CancellationToken cancellationToken)
    {
        logger.LogInformation("Register OTP for {Email}: {OtpCode}", email, otpCode);
        return Task.CompletedTask;
    }
}
