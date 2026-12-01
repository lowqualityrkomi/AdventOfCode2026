using Code;

string projectRoot = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, @"..\..\.."));
string inputPath = Path.Combine(projectRoot, "inputs", "1", "input.txt");

string input = File.ReadAllText(inputPath);

var adventOfCode = new DayOne();

var result = adventOfCode.PartTwo(input);

Console.WriteLine(result);