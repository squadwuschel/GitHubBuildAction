using Flux;
using Flux.Result;

namespace ResultPattern.Tests.TestData;

public class Car
{
    public required string Name { get; init; }
    
    private Car()
    {
        
    }

    public static Result<Car> Create(string name)
    {
        if (string.IsNullOrEmpty(name))
        {
            return Result<Car>.ValidationError("Car is empty");
        }
        
        return new Car() { Name =  name };
    }
}