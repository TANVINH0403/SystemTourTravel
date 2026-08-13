namespace SystemTourTravel.Modules.Auth.Application.Features.UserAccessManagement;

public sealed record UserRolesResponse(
    Guid UserId,
    IReadOnlyCollection<string> Roles);
