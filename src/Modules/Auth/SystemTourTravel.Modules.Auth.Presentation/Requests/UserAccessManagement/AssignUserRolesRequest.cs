namespace SystemTourTravel.Modules.Auth.Presentation.Requests.UserAccessManagement;

public sealed record AssignUserRolesRequest(IReadOnlyCollection<int> RoleIds);
