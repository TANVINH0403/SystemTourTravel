using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Authentication;

namespace SystemTourTravel.Modules.Auth.Infrastructure.Authentication;

public sealed class RefreshTokenGenerator(IOptions<JwtOptions> options) : IRefreshTokenGenerator
{
    private readonly JwtOptions _options = options.Value;

    public RefreshTokenValue Generate(DateTime utcNow)
    {
        var bytes = RandomNumberGenerator.GetBytes(64);
        var token = Convert.ToBase64String(bytes)
            .TrimEnd('=')
            .Replace('+', '-')
            .Replace('/', '_');
        var tokenHash = Hash(token);
        var expiresAt = utcNow.AddDays(_options.RefreshTokenExpirationDays);

        return new RefreshTokenValue(token, tokenHash, expiresAt);
    }

    public string Hash(string refreshToken)
    {
        var hashBytes = SHA256.HashData(Encoding.UTF8.GetBytes(refreshToken));

        return Convert.ToHexString(hashBytes);
    }
}
