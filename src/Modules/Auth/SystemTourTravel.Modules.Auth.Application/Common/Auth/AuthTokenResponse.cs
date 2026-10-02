namespace SystemTourTravel.Modules.Auth.Application.Common.Auth;

public sealed record AuthTokenResponse(
    Guid AccountId,
    string Email,
    IReadOnlyCollection<string> Roles,
    string AccessToken,
    DateTime AccessTokenExpiresAt,
    string RefreshToken,
    DateTime RefreshTokenExpiresAt);
