namespace SystemTourTravel.Modules.Auth.Presentation.Requests.RoleManagement;

public sealed record AssignRolePermissionsRequest(IReadOnlyCollection<int> PermissionIds, int? ExpectedVersion);
