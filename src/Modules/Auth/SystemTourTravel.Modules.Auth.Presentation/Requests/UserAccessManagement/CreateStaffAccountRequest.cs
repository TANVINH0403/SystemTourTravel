namespace SystemTourTravel.Modules.Auth.Presentation.Requests.UserAccessManagement;

public sealed record CreateStaffAccountRequest(
    string Email,
    string Password,
    string ConfirmPassword,
    IReadOnlyCollection<int> PermissionIds);
