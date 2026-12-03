using Code;

namespace Test;

public class DayThreeTest
{
    [TestCase("#...#\n.....\n.....\n.....\n#...#", 1)]
    [TestCase(".#..#\n.....\n.....\n.#..#\n.....", 1)]
    [TestCase(".....\n.....\n.##..\n.##..\n.....", 1)]
    [TestCase("#.###\n.##.#\n##.##\n.#.#.\n.##.#", 1)]
    [TestCase("#..#\n.##.\n.##.\n#..#", 2)]
    [TestCase("#...#\n.....\n..#.#\n.....\n#.#.#", 2)]
    [TestCase("#...#..\n.......\n..#...#\n.......\n#...#..\n.......\n..#...#", 2)]
    [TestCase(".##..\n.##.#\n.....\n#.##.\n..##.", 2)]
    [TestCase("#.#.#\n.....\n#.#.#\n.....\n#.#.#", 5)]
    [TestCase("#####\n#####\n#####\n#####\n#####", 30)]
    public void DayThree_Test(string input, int expected)
    {
        var adventOfCode = new DayThree();

        var result = adventOfCode.PartOne(input);
        
        Assert.That(result, Is.EqualTo(expected));
    }
    
    [TestCase("#...#\n.....\n.....\n.....\n#...#", 1)]
    [TestCase(".#...\n....#\n.....\n#....\n...#.", 1)]
    [TestCase("..#..\n.....\n#...#\n.....\n..#..", 1)]
    [TestCase("....#..\n.......\n#......\n.......\n......#\n.......\n..#....", 1)]
    [TestCase("#..#..#\n.......\n.......\n#..#..#\n.......\n.......\n#..#..#", 6)]
    [TestCase("..#....\n....#..\n.#....#\n...#...\n#....#.\n..#....\n....#..", 6)]
    [TestCase("#.###\n.##.#\n##.##\n.#.#.\n.##.#", 5)]
    [TestCase("#######\n#######\n#######\n#######\n#######\n#######\n#######", 196)]
    public void DayThreePartTwo_Test(string input, int expected)
    {
        var adventOfCode = new DayThree();

        var result = adventOfCode.PartTwo(input);

        Assert.That(result, Is.EqualTo(expected));
    }
}