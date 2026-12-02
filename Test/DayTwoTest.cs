using Code;

namespace Test;

public class DayTwoTest
{
    [Theory]
    [InlineData("obbvb", 16)]
    [InlineData("roygbv", 11)]
    [InlineData("vbgyor", 30)]
    [InlineData("vvvvvv", 35)]
    public void DayTwoExample_Test(string input, int expected)
    {
        var adventOfCode = new DayTwo();

        var result = adventOfCode.PartOne(input);
        
        Assert.Equal(expected, result);
    }
    
    [Theory]
    [InlineData("rybryb", 32)]
    [InlineData("vrvbvg", 33)]
    [InlineData("groovyyoyo", 55)]
    [InlineData("roygbvroygbvroygbv", 103)]
    public void DayTwoPartTwoExample_Test(string input, int expected)
    {
        var adventOfCode = new DayTwo();

        var result = adventOfCode.PartTwo(input);

        Assert.Equal(expected, result);
    }
}