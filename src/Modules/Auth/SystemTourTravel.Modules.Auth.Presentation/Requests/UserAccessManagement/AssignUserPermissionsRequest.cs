namespace SystemTourTravel.Modules.Auth.Presentation.Requests.UserAccessManagement;

public sealed record AssignUserPermissionsRequest(IReadOnlyCollection<int> PermissionIds);
