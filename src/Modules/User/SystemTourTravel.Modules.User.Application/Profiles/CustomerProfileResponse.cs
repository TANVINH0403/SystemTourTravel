namespace SystemTourTravel.Modules.User.Application.Profiles;

public sealed record CustomerProfileResponse(
    string FullName,
    DateOnly? DateOfBirth,
    string? AvatarUrl,
    byte? Gender,
    string? Address,
    string? IdentityNumber);
