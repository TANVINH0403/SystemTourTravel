namespace SystemTourTravel.Modules.Auth.Application.Features.AccountManagement.AssignAccountRoles;

public sealed record AccountRolesResponse(
    Guid UserId,
    IReadOnlyCollection<string> Roles);
