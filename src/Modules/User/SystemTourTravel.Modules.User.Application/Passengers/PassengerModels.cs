namespace SystemTourTravel.Modules.User.Application.Passengers;

public sealed record PassengerInput(
    string FullName,
    DateOnly? DateOfBirth,
    byte? Gender,
    string? IdentityNumber,
    string? PhoneNumber,
    string? Relationship);

public sealed record PassengerResponse(
    Guid Id,
    string FullName,
    DateOnly? DateOfBirth,
    byte? Gender,
    string? IdentityNumber,
    string? PhoneNumber,
    string? Relationship,
    DateTime CreatedAt,
    DateTime? UpdatedAt);

public sealed record PagedPassengerResponse(
    int Page,
    int PageSize,
    int TotalCount,
    IReadOnlyCollection<PassengerResponse> Items);
