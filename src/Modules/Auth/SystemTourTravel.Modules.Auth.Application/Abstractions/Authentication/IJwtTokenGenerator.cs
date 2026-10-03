using SystemTourTravel.Modules.Auth.Domain.Accounts;

namespace SystemTourTravel.Modules.Auth.Application.Abstractions.Authentication;

public interface IJwtTokenGenerator
{
    AccessToken Generate(
        Account account,
        IReadOnlyCollection<string> roleCodes,
        IReadOnlyCollection<string> permissionCodes);
}

public sealed record AccessToken(string Token, string JwtId, DateTime ExpiresAt);
