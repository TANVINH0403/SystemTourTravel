namespace SystemTourTravel.Modules.Auth.Application.Abstractions;

public interface IEmailVerificationSender
{
    Task SendRegisterOtpAsync(string email, string otpCode, CancellationToken cancellationToken);
}
