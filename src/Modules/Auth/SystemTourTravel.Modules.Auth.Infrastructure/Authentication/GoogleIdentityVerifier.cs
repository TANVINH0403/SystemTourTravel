using Google.Apis.Auth;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Authentication;

namespace SystemTourTravel.Modules.Auth.Infrastructure.Authentication;

public sealed class GoogleIdentityVerifier(
    IOptions<GoogleAuthOptions> options,
    ILogger<GoogleIdentityVerifier> logger)
    : IGoogleIdentityVerifier
{
    private readonly GoogleAuthOptions _options = options.Value;

    public async Task<GoogleIdentity?> VerifyAsync(string idToken, CancellationToken cancellationToken)
    {
        if (_options.ClientIds.Length == 0)
        {
            logger.LogWarning("Google login attempted but no Google client id is configured.");
            return null;
        }

        try
        {
            var payload = await GoogleJsonWebSignature.ValidateAsync(
                idToken,
                new GoogleJsonWebSignature.ValidationSettings
                {
                    Audience = _options.ClientIds
                });

            return new GoogleIdentity(
                payload.Subject,
                payload.Email,
                payload.EmailVerified);
        }
        catch (InvalidJwtException exception)
        {
            logger.LogWarning(exception, "Google ID token validation failed.");
            return null;
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Unexpected error while validating Google ID token.");
            return null;
        }
    }
}
