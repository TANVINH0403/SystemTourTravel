using SystemTourTravel.Modules.Auth.Domain.Users;

namespace SystemTourTravel.Modules.Auth.Application.Abstractions.Authentication;

public interface IJwtTokenGenerator
{
    AccessToken Generate(
        User user,
        IReadOnlyCollection<string> roleCodes,
        IReadOnlyCollection<string> permissionCodes);
}

public sealed record AccessToken(string Token, string JwtId, DateTime ExpiresAt);
