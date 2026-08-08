namespace SystemTourTravel.Modules.Auth.Application.Abstractions.Notifications;

public interface ISmsOtpSender
{
    Task SendOtpAsync(
        string phoneNumber,
        string otpCode,
        string purpose,
        CancellationToken cancellationToken);
}
