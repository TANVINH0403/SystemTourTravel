using Microsoft.Extensions.Logging;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Notifications;

namespace SystemTourTravel.Modules.Auth.Infrastructure.Otp;

public sealed class LoggingSmsOtpSender(ILogger<LoggingSmsOtpSender> logger) : ISmsOtpSender
{
    public Task SendOtpAsync(
        string phoneNumber,
        string otpCode,
        string purpose,
        CancellationToken cancellationToken)
    {
        logger.LogInformation(
            "SMS OTP for {PhoneNumber}; Purpose={Purpose}: {OtpCode}",
            phoneNumber,
            purpose,
            otpCode);

        return Task.CompletedTask;
    }
}
