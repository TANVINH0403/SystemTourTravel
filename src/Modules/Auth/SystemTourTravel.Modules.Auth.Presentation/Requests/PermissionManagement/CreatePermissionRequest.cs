namespace SystemTourTravel.Modules.Auth.Presentation.Requests.PermissionManagement;

public sealed record CreatePermissionRequest(
    string Code,
    string Name,
    string Group,
    string? Description);
