using FluentAssertions;
using NUnit.Framework;
using ResultPattern.Tests.TestData;

namespace ResultPattern.Tests;

[TestFixture]
public class ResultTests
{
    [TestCase("name")]
    [TestCase("hallo welt")]
    [TestCase(" ")]
    public void Create_Should_Succeed(string name)
    {
        var result = Car.Create(name);
        
        result.Should().NotBeNull();
        result.Value.Should().NotBeNull();
        result.Value.Name.Should().Be(name);
        result.IsFailure.Should().BeFalse();
        result.IsSuccess.Should().BeTrue();
        
    }
    
    [TestCase(null)]
    [TestCase("")]
    public void Create_Should_Fail(string? name)
    {
        var result = Car.Create(name!);
        
        result.Should().NotBeNull();
        result.IsFailure.Should().BeTrue();
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().NotBeNull();
        result.Error!.Message.Should().Be("Car is empty");
        
    }
}