namespace SystemTourTravel.Modules.Auth.Presentation.Requests.RoleManagement;

public sealed record CreateRoleRequest(string Code, string RoleName, string? Description);
