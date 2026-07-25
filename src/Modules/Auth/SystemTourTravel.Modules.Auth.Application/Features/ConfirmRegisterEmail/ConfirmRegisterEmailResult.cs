namespace SystemTourTravel.Modules.Auth.Application.Features.ConfirmRegisterEmail;

public sealed record ConfirmRegisterEmailResult(
    bool IsSuccess,
    Guid? UserId,
    string? Email,
    string? ErrorCode,
    string? ErrorMessage)
{
    public static ConfirmRegisterEmailResult Success(Guid userId, string email)
    {
        return new ConfirmRegisterEmailResult(true, userId, email, null, null);
    }

    public static ConfirmRegisterEmailResult Failure(string errorCode, string errorMessage)
    {
        return new ConfirmRegisterEmailResult(false, null, null, errorCode, errorMessage);
    }
}
