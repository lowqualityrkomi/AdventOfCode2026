using Code;

namespace Test;

public class DayFourTest
{
    
    [Test]
    public void DayFour_Test()
    {
        string input = "rgbrgbrgbr\n?rv\no??v???y\n??bg?v??\n??b?????\n???";
        
        var adventOfCode = new DayFour();

        var result = adventOfCode.PartOne(input);
        
        Assert.That(result, Is.EqualTo(16));
    }
    
    [Test]
    public void DayFourPartTwo_Test()
    {
        string input = "rro??\n?g\n?g???\n??r?????\n??g?\n??\nyy?v?o\n???v\nb?g??\n?y??v?or\n????r?o\n??\n?????\n?r??v?r";
        
        var adventOfCode = new DayFour();

        var result = adventOfCode.PartTwo(input);
        
        Assert.That(result, Is.EqualTo(16));
    }
}