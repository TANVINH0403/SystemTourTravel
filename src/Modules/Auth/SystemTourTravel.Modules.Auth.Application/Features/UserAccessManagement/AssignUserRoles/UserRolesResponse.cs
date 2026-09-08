namespace SystemTourTravel.Modules.Auth.Application.Features.UserAccessManagement.AssignUserRoles;

public sealed record UserRolesResponse(
    Guid UserId,
    IReadOnlyCollection<string> Roles);
