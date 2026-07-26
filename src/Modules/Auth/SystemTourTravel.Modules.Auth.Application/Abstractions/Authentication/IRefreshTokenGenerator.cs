namespace SystemTourTravel.Modules.Auth.Application.Abstractions.Authentication;

public interface IRefreshTokenGenerator
{
    RefreshTokenValue Generate(DateTime utcNow);

    string Hash(string refreshToken);
}

public sealed record RefreshTokenValue(string Token, string TokenHash, DateTime ExpiresAt);
