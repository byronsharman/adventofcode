using System.Text.Json;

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

Console.WriteLine("started");
var d = new Dictionary<string, int>();
var shit = readAllLines()
    .Select(int.Parse)
    .GroupBy(x => x)
    .OrderByDescending(g => g.Count())
    .Take(3)
    .Select(g => g.Key)
    .Aggregate((acc, n) => acc * n);
Console.WriteLine(JsonSerializer.Serialize(shit));
