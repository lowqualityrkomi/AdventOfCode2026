namespace Code;

public class DayFour
{
    public long PartOne(string input)
    {
        long total = 0;
        var barcodes = GetBarcodes(input);

        foreach (var barcode in barcodes)
        {
            total += GetResult(barcode);
        }

        return total;
    }

    private long GetResult(string barcode)
    {
        var result = 0;
        var chars = barcode.ToCharArray();

        for (int k = 1; k <= chars.Length; k++)
        {
            char[] slots = new char[k];
            bool hasConflict = false;

            for (int i = 0; i < chars.Length; i++)
            {
                if (chars[i] == '?')
                    continue;

                var weight = i % k;

                if (slots[weight] == '\0')
                {
                    slots[weight] = chars[i];
                }
                else if (slots[weight] != chars[i])
                {
                    hasConflict = true;
                    break;
                }
            }

            if (!hasConflict)
            {
                result = k;
                break;
            }
        }

        return result;
    }

    public long PartTwo(string input)
    {
        var barcode = string.Concat(GetBarcodes(input));
        return GetResult(barcode);
    }
    
    private static string[] GetBarcodes(string input)
    {
        return input
            .Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries)
            .Select(line => line.Trim())
            .Where(line => line.Length > 0)
            .ToArray();
    }
}