namespace SystemTourTravel.Modules.Auth.Presentation.Requests.Authentication;

public sealed record RegisterRequest(
    string Email,
    string Password,
    string ConfirmPassword);

public sealed record ConfirmRegisterEmailRequest(
    string Email,
    string OtpCode);
