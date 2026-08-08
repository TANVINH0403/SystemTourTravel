namespace SystemTourTravel.BuildingBlocks.Results;

public record Result(bool IsSuccess, Error? Error)
{
    public static Result Success()
    {
        return new Result(true, null);
    }

    public static Result Failure(string errorCode, string errorMessage)
    {
        return new Result(false, new Error(errorCode, errorMessage));
    }
}
    
public sealed record Result<T>(bool IsSuccess, T? Value, Error? Error) : Result(IsSuccess, Error)
{
    public static Result<T> Success(T value)
    {
        return new Result<T>(true, value, null);
    }

    public new static Result<T> Failure(string errorCode, string errorMessage)
    {
        return new Result<T>(false, default, new Error(errorCode, errorMessage));
    }
}
