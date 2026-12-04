using Code;

string projectRoot = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, @"..\..\.."));
string inputPath = Path.Combine(projectRoot, "inputs", "4", "input.txt");

string input = File.ReadAllText(inputPath);

var adventOfCode = new DayFour();

var result = adventOfCode.PartTwo(input);

Console.WriteLine(result);