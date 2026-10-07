using System.Text.Json.Serialization;

namespace SystemTourTravel.Modules.User.Presentation.Requests;

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record SavePassengerRequest(
    string FullName,
    DateOnly? DateOfBirth,
    byte? Gender,
    string? IdentityNumber,
    string? PhoneNumber,
    string? Relationship);
