namespace SystemTourTravel.Modules.Auth.Application.Abstractions.Authentication;

public interface IGoogleIdentityVerifier
{
    Task<GoogleIdentity?> VerifyAsync(string idToken, CancellationToken cancellationToken);
}

public sealed record GoogleIdentity(
    string Subject,
    string Email,
    bool EmailVerified);
