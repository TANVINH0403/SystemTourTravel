namespace SystemTourTravel.Modules.Auth.Presentation.Requests.PermissionManagement;

public sealed record UpdatePermissionRequest(
    string Name,
    string Group,
    string? Description,
    int? ExpectedVersion);
