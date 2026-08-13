namespace SystemTourTravel.Modules.Auth.Application.Features.PasswordRecovery;

public sealed record OtpResponse(string Email, DateTime OtpExpiresAt);
