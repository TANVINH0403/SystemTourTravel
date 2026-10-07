using System.Text.Json.Serialization;

namespace SystemTourTravel.Modules.User.Presentation.Requests;

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record UpdateMyProfileRequest(
    string FullName,
    DateOnly? DateOfBirth,
    string? AvatarUrl,
    byte? Gender,
    string? Address,
    string? IdentityNumber);
