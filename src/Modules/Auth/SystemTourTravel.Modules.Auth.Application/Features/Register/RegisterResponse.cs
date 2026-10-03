namespace SystemTourTravel.Modules.Auth.Application.Features.Register;

public sealed record RegisterResponse(Guid AccountId, string Email, DateTime OtpExpiresAt);
