using Microsoft.Extensions.Logging;
using Polly;
using Polly.Retry;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Notifications;

namespace SystemTourTravel.Modules.Auth.Infrastructure.Otp;

public sealed class RetryingSmsOtpSender(
    LoggingSmsOtpSender innerSender,
    ILogger<RetryingSmsOtpSender> logger) : ISmsOtpSender
{
    private readonly AsyncRetryPolicy _retryPolicy = Policy
        .Handle<Exception>()
        .WaitAndRetryAsync(
            retryCount: 3,
            sleepDurationProvider: retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)),
            onRetry: (exception, delay, retryAttempt, _) =>
            {
                logger.LogWarning(
                    exception,
                    "SMS OTP retry {RetryAttempt} after {Delay}.",
                    retryAttempt,
                    delay);
            });

    public Task SendOtpAsync(
        string phoneNumber,
        string otpCode,
        string purpose,
        CancellationToken cancellationToken)
    {
        return _retryPolicy.ExecuteAsync(
            cancellationToken => innerSender.SendOtpAsync(phoneNumber, otpCode, purpose, cancellationToken),
            cancellationToken);
    }
}
