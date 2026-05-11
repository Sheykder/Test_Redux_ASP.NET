namespace TestingDemo.Tests;
using TestingDemo.Core;

public class UnitTest1
{
    [Fact]
    public void Test1()
    {
        // Arrange
        var greeter = new Class1();

        // Act
        var result = greeter.GetGreeting();

        // Assert
        Assert.Equal("Hello, World!", result);
    }
}
