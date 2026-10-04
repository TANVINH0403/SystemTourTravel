namespace SystemTourTravel.Modules.Auth.Presentation.Requests.PermissionManagement;

public sealed record UpdatePermissionStatusRequest(bool? IsActive, int? ExpectedVersion);
