var instructions = Console.ReadLine();
if (instructions == null) throw new InvalidDataException();

// part 2
instructions = new string(instructions.OrderBy(c => "rvbgyo".IndexOf(c)).ToArray());

var poses = new Dictionary<char, int>{
    {'r', 0},
    {'o', 1},
    {'y', 2},
    {'g', 3},
    {'b', 4},
    {'v', 5},
};
var pos = 0;
var distance = 0;
foreach (char c in instructions)
{
    distance += poses[c] - pos;
    if (poses[c] <= pos)
    {
        distance += 6;
    }
    pos = distance % poses.Count();
}
Console.WriteLine(distance);
