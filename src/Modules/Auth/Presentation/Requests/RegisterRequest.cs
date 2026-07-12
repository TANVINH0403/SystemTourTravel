namespace SystemTourTravel.Modules.Auth.Presentation.Requests;

public sealed record RegisterRequest(
    string Email,
    string Password,
    string ConfirmPassword);

public sealed record ConfirmRegisterEmailRequest(
    string Email,
    string OtpCode);
