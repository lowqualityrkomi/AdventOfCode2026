namespace Code;

public class DayOne
{
    public int PartOne(string input)
    {
        Dictionary<int, int> dict = GetCountedIds(input);

        int[] top = dict.OrderByDescending(x => x.Value).Take(3).Select(x => x.Key).ToArray();
        
        return top[0] * top[1] * top[2];
    }

    public int? PartTwo(string input)
    {
        Dictionary<int, int> dict = GetCountedIds(input);

        int[] top = dict.OrderBy(x => x.Value).Take(3).Select(x => x.Key).ToArray();
        
        return top[0] * top[1] * top[2];
    }

    private Dictionary<int, int> GetCountedIds(string input)
    {
        int[] ids = input
            .Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries)
            .Select(line => line.Trim())
            .Where(line => line.Length > 0)
            .Select(int.Parse)
            .Order()
            .ToArray();
        
        int[] distinctIds = ids.Distinct().OrderBy(x => x).ToArray();
        Dictionary<int, int> dict = new Dictionary<int, int>();

        for (int i = 0; i < distinctIds.Length; i++)
        {
            dict.Add(distinctIds[i], ids.Count(x => x == distinctIds[i]));
        }

        return dict;
    }
}