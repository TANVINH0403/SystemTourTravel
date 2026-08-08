namespace SystemTourTravel.Modules.Auth.Application.Features.Register;

public sealed record RegisterResponse(Guid UserId, string Email, DateTime OtpExpiresAt);
