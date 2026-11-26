namespace Clothess.Core;

public sealed class Result
{
    public Error? Error { get; init; }
    public bool IsFailure { get; init; }
    public bool IsSuccess { get; init; }

    public static Result Success()
    {
        return new Result() { IsSuccess = true };
    }

    public static Result Failure(Error error)
    {
        return new Result() { Error = error, IsFailure = true };
    }
}

public sealed class Result<T>
{
    public T? Value { get; init; }
    public Error? Error { get; init; }
    public bool IsFailure { get; init; }
    public bool IsSuccess { get; init; }

    public static Result<T> Success(T value)
    {
        return new Result<T>() { Value = value, IsSuccess = true };
    }

    public static Result<T> Failure(Error error)
    {
        return new Result<T>() { Error = error, IsFailure = true };
    }
}
