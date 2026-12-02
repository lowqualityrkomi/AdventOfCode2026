using Microsoft.VisualBasic.CompilerServices;

namespace Code;

public class DayTwo
{
    private const string Colors = "roygbv";
    // Part two
    private const string BestOrder = "rvbgyo";

    public int PartOne(string input)
    {
        int current = 0;
        int total = 0;

        foreach (char c in input.Where(ch => !char.IsWhiteSpace(ch)))
        {
            int target = Colors.IndexOf(c);

            total += GetDistance(current, target);
            current = target;
        }

        return total;
    }

    public int? PartTwo(string input)
    {
        char[] rearranged = input
            .Where(ch => !char.IsWhiteSpace(ch))
            .OrderBy(ch => BestOrder.IndexOf(ch))
            .ToArray();

        return PartOne(new string(rearranged));
    }
    
    private static int GetDistance(int from, int to)
    {
        return (to - from + 5) % 6 + 1;
    }
}