using Code;

namespace Test;

public class DayOneTest
{
    [Test]
    public void DayOneExample_Test()
    {
        var adventOfCode = new DayOne();

        string input = "57\n57\n55\n57\n76\n78\n57\n45\n43\n78\n43\n76\n43\n78\n57\n45\n57\n76\n43\n43\n76";

        var result = adventOfCode.PartOne(input);
        
        Assert.That(result, Is.EqualTo(186276));
    }
    
    [Test]
    public void DayOneExamplePartTwo_Test()
    {
        var adventOfCode = new DayOne();
        
        string input = "57\n57\n55\n57\n76\n78\n57\n45\n43\n78\n43\n76\n43\n78\n57\n45\n57\n76\n43\n43\n76";

        var result = adventOfCode.PartTwo(input);
        
        Assert.That(result, Is.EqualTo(193050));
    }
}