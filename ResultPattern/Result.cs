using System.Runtime.InteropServices.JavaScript;

namespace ResultPattern;

public class Result<T>
{
    public T? Value { get; }
    public ErrorResult? Error { get; }
    
    public Result(T? value)
    {
        Value = value;
    }

    private Result(ErrorResult error)
    {
        Error = error;
    }
    
    public static Result<T> ValidationError(string message)
    {
        return new Result<T>(new ErrorResult() { Message = message });
    }
}