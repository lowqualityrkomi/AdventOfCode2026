namespace Code;

public class DayThree
{
    public int PartOne(string input)
    {
        var map = GetMap(input);
        int rows = map.GetLength(0);
        int cols = map.GetLength(1);
        int squares = 0;

        for (int row = 0; row < rows; row++)
        {
            for (int col = 0; col < cols; col++)
            {
                if (map[row, col] != '#')
                    continue;

                for (int size = 1; row + size < rows && col + size < cols; size++)
                {
                    if (map[row, col + size] == '#' &&
                        map[row + size, col] == '#' &&
                        map[row + size, col + size] == '#')
                    {
                        squares++;
                    }
                }
            }
        }

        return squares;
    }

    public int PartTwo(string input)
    {
        var map = GetMap(input);
        int rows = map.GetLength(0);
        int cols = map.GetLength(1);

        var trees = new List<(int row, int col)>();
        for (int row = 0; row < rows; row++)
        {
            for (int col = 0; col < cols; col++)
            {
                if (map[row, col] == '#')
                    trees.Add((row, col));
            }
        }

        int squares = 0;

        for (int i = 0; i < trees.Count; i++)
        {
            var top = trees[i];
            
            for (int j = i + 1; j < trees.Count; j++)
            {
                var right = trees[j];
                int dRow = right.row - top.row;
                int dCol = right.col - top.col;
                
                if (dRow < 0 || dCol <= 0)
                    continue;

                int bottomRow = top.row + dCol + dRow;
                int bottomCol = top.col - dRow + dCol;
                int leftRow = top.row + dCol;
                int leftCol = top.col - dRow;

                if (HasTree(map, rows, cols, bottomRow, bottomCol) &&
                    HasTree(map, rows, cols, leftRow, leftCol))
                {
                    squares++;
                }
            }
        }

        return squares;
    }

    private static bool HasTree(char[,] map, int rows, int cols, int row, int col)
        => row >= 0 && row < rows && col >= 0 && col < cols && map[row, col] == '#';

    private static char[,] GetMap(string input)
    {
        var lines = input
            .Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries)
            .Select(line => line.Trim())
            .Where(line => line.Length > 0)
            .ToArray();

        int rows = lines.Length;
        int cols = lines[0].Length;
        var map = new char[rows, cols];

        for (int row = 0; row < rows; row++)
        {
            for (int col = 0; col < cols; col++)
            {
                map[row, col] = lines[row][col];
            }
        }

        return map;
    }
}