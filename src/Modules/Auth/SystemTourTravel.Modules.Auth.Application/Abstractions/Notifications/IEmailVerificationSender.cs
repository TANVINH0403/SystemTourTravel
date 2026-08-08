namespace SystemTourTravel.Modules.Auth.Application.Abstractions.Notifications;

public interface IEmailVerificationSender
{
    Task SendRegisterOtpAsync(string email, string otpCode, CancellationToken cancellationToken);

    Task SendPasswordResetOtpAsync(string email, string otpCode, CancellationToken cancellationToken);
}
