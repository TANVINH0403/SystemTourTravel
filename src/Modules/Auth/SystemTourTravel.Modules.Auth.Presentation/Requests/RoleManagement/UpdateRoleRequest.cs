namespace SystemTourTravel.Modules.Auth.Presentation.Requests.RoleManagement;

public sealed record UpdateRoleRequest(string RoleName, string? Description, int? ExpectedVersion);
