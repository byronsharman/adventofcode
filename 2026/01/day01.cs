IEnumerable<string> readAllLines()
{
    var lines = new List<string>();
    var raw = Console.ReadLine();
    while (raw != null)
    {
        lines.Add(raw);
        raw = Console.ReadLine();
    }
    return lines;
}

var d = new Dictionary<string, int>();
var outcome = readAllLines()
    .Select(int.Parse)
    .GroupBy(x => x)
    // .OrderByDescending(g => g.Count()) // Part 1
    .OrderBy(g => g.Count()) // Part 2
    .Take(3)
    .Select(g => g.Key)
    .Aggregate((acc, n) => acc * n);
Console.WriteLine(outcome);
