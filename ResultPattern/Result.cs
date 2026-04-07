using ResultPattern;

namespace Flux.Result;

public class Result<T>
{
    public T? Value { get; }
    public ErrorResult? Error { get; }
    
    public bool IsSuccess => Error == null;
    public bool IsFailure => Error != null;
    
    private Result(T? value)
    {
        Value = value;
    }

    private Result(ErrorResult error)
    {
        Error = error;
    }
    
    public static Result<T> Ok(T? value)
    {
        return new Result<T>(value);
    }

    public static Result<T> ValidationError(string message)
    {
        return new Result<T>(new ErrorResult() { Message = message });
    }
    
    public static implicit operator Result<T>(T value)
    {
        return new Result<T>(value);
    }
}