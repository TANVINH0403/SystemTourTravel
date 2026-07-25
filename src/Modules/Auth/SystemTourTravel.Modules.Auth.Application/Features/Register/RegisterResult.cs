namespace SystemTourTravel.Modules.Auth.Application.Features.Register;

public sealed record RegisterResult(
    bool IsSuccess,
    RegisterResponse? Registration,
    string? ErrorCode,
    string? ErrorMessage)
{
    public static RegisterResult Success(RegisterResponse registration)
    {
        return new RegisterResult(true, registration, null, null);
    }

    public static RegisterResult Failure(string errorCode, string errorMessage)
    {
        return new RegisterResult(false, null, errorCode, errorMessage);
    }
}
