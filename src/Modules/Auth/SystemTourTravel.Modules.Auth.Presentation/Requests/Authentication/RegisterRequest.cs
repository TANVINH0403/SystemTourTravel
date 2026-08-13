namespace SystemTourTravel.Modules.Auth.Presentation.Requests.Authentication;

public sealed record RegisterRequest(
    string Email,
    string Username,
    string Password,
    string ConfirmPassword);

public sealed record ConfirmRegisterEmailRequest(
    string Email,
    string OtpCode);

public sealed record ResendRegisterOtpRequest(string Email);

public sealed record ForgotPasswordRequest(string Email);

public sealed record ResetPasswordRequest(
    string Email,
    string OtpCode,
    string NewPassword,
    string ConfirmPassword);

public sealed record ChangePasswordRequest(
    string CurrentPassword,
    string NewPassword,
    string ConfirmPassword);
