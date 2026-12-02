string readlineWrapper() {
	var thingy = Console.ReadLine();
	if (thingy is null) throw new InvalidOperationException();
	Console.WriteLine(thingy);
	return thingy;
}

Console.WriteLine("started");
var d = new Dictionary<string, int>();
string line = readlineWrapper();
// string line = Console.ReadLine();
// while (line != null) {
// 	if (d.Contains(line)) {
// 		d[line]++;
// 	} else {
// 		d[line] = 1;
// 	}
// 	line = Console.ReadLine();
// }
// Console.WriteLine(f);
