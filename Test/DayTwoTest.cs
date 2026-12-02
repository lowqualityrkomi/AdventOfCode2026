using Code;

namespace Test;

public class DayTwoTest
{
    [TestCase("obbvb", 16)]
    [TestCase("roygbv", 11)]
    [TestCase("vbgyor", 30)]
    [TestCase("vvvvvv", 35)]
    public void DayTwoExample_Test(string input, int expected)
    {
        var adventOfCode = new DayTwo();

        var result = adventOfCode.PartOne(input);
        
        Assert.That(result, Is.EqualTo(expected));
    }
    
    [TestCase("rybryb", 32)]
    [TestCase("vrvbvg", 33)]
    [TestCase("groovyyoyo", 55)]
    [TestCase("roygbvroygbvroygbv", 103)]
    public void DayTwoPartTwoExample_Test(string input, int expected)
    {
        var adventOfCode = new DayTwo();

        var result = adventOfCode.PartTwo(input);

        Assert.That(result, Is.EqualTo(expected));
    }
}