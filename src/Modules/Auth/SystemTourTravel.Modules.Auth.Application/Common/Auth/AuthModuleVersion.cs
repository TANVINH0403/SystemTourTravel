namespace SystemTourTravel.Modules.Auth.Application.Common.Auth;

public static class AuthModuleVersion
{
    public const string Module = "Auth";
    public const string Version = "1.1.0";
    public const string ReleasedAt = "2026-09-29";

    public static readonly string[] Capabilities =
    [
        "Password login",
        "Google login",
        "Refresh token",
        "Email OTP verification",
        "Redis OTP storage",
        "RBAC authorization",
        "Permission management",
        "Role management",
        "Staff account management",
        "Owner role and staff-scoped access management",
        "Rate limiting",
        "SMTP retry policy",
        "Auth monitoring",
        "Health checks"
    ];
}

public sealed record AuthModuleVersionResponse(
    string Module,
    string Version,
    string ReleasedAt,
    IReadOnlyCollection<string> Capabilities);
