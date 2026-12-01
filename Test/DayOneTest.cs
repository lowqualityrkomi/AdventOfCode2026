using Code;

namespace Test;

public class DayOneTest
{
    [Fact]
    public void DayOneExample_Test()
    {
        var adventOfCode = new DayOne();

        string input = "57\n57\n55\n57\n76\n78\n57\n45\n43\n78\n43\n76\n43\n78\n57\n45\n57\n76\n43\n43\n76";

        var result = adventOfCode.PartOne(input);
        
        Assert.Equal(expected: 186276, result);
    }
    
    [Fact]
    public void DayOneExamplePartTwo_Test()
    {
        var adventOfCode = new DayOne();
        
        string input = "57\n57\n55\n57\n76\n78\n57\n45\n43\n78\n43\n76\n43\n78\n57\n45\n57\n76\n43\n43\n76";

        var result = adventOfCode.PartTwo(input);
        
        Assert.Equal(expected: 193050, result);
    }
}