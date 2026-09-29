namespace SystemTourTravel.Modules.Auth.Presentation.Requests.AccountManagement;

public sealed record CreateOwnerAccountRequest(
    string Email,
    string Password,
    string ConfirmPassword);
