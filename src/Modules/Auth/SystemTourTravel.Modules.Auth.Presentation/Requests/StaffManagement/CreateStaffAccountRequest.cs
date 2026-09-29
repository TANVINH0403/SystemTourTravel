namespace SystemTourTravel.Modules.Auth.Presentation.Requests.StaffManagement;

public sealed record CreateStaffAccountRequest(
    string Email,
    string Password,
    string ConfirmPassword,
    IReadOnlyCollection<int> PermissionIds);
