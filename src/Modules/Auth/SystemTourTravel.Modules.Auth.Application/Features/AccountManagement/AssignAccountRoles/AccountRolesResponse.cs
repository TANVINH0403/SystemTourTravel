namespace SystemTourTravel.Modules.Auth.Application.Features.AccountManagement.AssignAccountRoles;

public sealed record AccountRolesResponse(
    Guid AccountId,
    IReadOnlyCollection<string> Roles,
    int Version = 0);
