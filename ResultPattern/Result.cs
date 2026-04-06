using System.Runtime.InteropServices.JavaScript;

namespace ResultPattern;

public class Result<T>
{
    public T Value { get; }
    public ErrorResult? Error { get; }
    
    public Result(T value)
    {
        Value = value;
    }
}