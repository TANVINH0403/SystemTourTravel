namespace SystemTourTravel.Modules.Auth.Presentation.Requests.RoleManagement;

public sealed record UpdateRoleStatusRequest(bool? IsActive, int? ExpectedVersion);
