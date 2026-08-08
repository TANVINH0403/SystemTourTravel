using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Polly;
using Polly.Retry;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Notifications;

namespace SystemTourTravel.Modules.Auth.Infrastructure.Emails;

public sealed class SmtpEmailVerificationSender(
    IOptions<SmtpEmailOptions> options,
    ILogger<SmtpEmailVerificationSender> logger) : IEmailVerificationSender
{
    private readonly SmtpEmailOptions _options = options.Value;
    private readonly AsyncRetryPolicy _retryPolicy = Policy
        .Handle<SmtpException>()
        .Or<TimeoutException>()
        .Or<IOException>()
        .WaitAndRetryAsync(
            retryCount: 3,
            sleepDurationProvider: retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)),
            onRetry: (exception, delay, retryAttempt, _) =>
            {
                logger.LogWarning(
                    exception,
                    "SMTP send OTP retry {RetryAttempt} after {Delay}.",
                    retryAttempt,
                    delay);
            });

    public async Task SendRegisterOtpAsync(string email, string otpCode, CancellationToken cancellationToken)
    {
        await SendOtpAsync(
            email,
            "Verify your System Tour Travel account",
            CreateRegisterOtpBody(otpCode),
            cancellationToken);
    }

    public async Task SendPasswordResetOtpAsync(string email, string otpCode, CancellationToken cancellationToken)
    {
        await SendOtpAsync(
            email,
            "Reset your System Tour Travel password",
            CreatePasswordResetOtpBody(otpCode),
            cancellationToken);
    }

    private async Task SendOtpAsync(
        string email,
        string subject,
        string body,
        CancellationToken cancellationToken)
    {
        using var message = new MailMessage
        {
            From = new MailAddress(_options.FromEmail, _options.FromName),
            Subject = subject,
            Body = body,
            IsBodyHtml = true
        };

        message.To.Add(email);

        await _retryPolicy.ExecuteAsync(
            async cancellationToken =>
            {
                using var smtpClient = new SmtpClient(_options.Host, _options.Port)
                {
                    EnableSsl = _options.EnableSsl,
                    Timeout = _options.TimeoutSeconds * 1000
                };

                if (!string.IsNullOrWhiteSpace(_options.UserName))
                {
                    smtpClient.Credentials = new NetworkCredential(_options.UserName, _options.Password);
                }

                await smtpClient.SendMailAsync(message, cancellationToken);
            },
            cancellationToken);
    }

    private static string CreateRegisterOtpBody(string otpCode)
    {
        return $"""
            <p>Your System Tour Travel verification code is:</p>
            <h2>{WebUtility.HtmlEncode(otpCode)}</h2>
            <p>This code expires in 10 minutes.</p>
            <p>If you did not create an account, you can ignore this email.</p>
            """;
    }

    private static string CreatePasswordResetOtpBody(string otpCode)
    {
        return $"""
            <p>Your System Tour Travel password reset code is:</p>
            <h2>{WebUtility.HtmlEncode(otpCode)}</h2>
            <p>This code expires in 10 minutes.</p>
            <p>If you did not request a password reset, you can ignore this email.</p>
            """;
    }
}
