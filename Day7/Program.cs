var lines = await File.ReadAllLinesAsync("input.txt");

// Part 1

var locations = new Dictionary<string, (int X, int Y)>();

int initialCount;
int finalCount;

do
{
    initialCount = locations.Count;

    foreach (var line in lines)
    {
        var parts = line.Split(" ");

        if (parts.Contains("at"))
        {
            string name = parts[0];
            var coordinates = parts[3].Split(",");
            int x = int.Parse(coordinates[0]);
            int y = int.Parse(coordinates[1]);
            locations[name] = (x, y);
        }

        if (parts.Contains("from"))
        {
            string name = parts[0];
            string fromLocation = parts[4];

            if (locations.ContainsKey(fromLocation))
            {
                var changes = parts[2].Split(",");
                int x = locations[fromLocation].X + int.Parse(changes[0]);
                int y = locations[fromLocation].Y + int.Parse(changes[1]);

                locations[name] = (x, y);
            }

            if (locations.ContainsKey(name))
            {
                var changes = parts[2].Split(",");
                int x = locations[name].X + (int.Parse(changes[0]) > 0 ? int.Parse(changes[0]) : -int.Parse(changes[0]));
                int y = locations[name].Y + (int.Parse(changes[1]) > 0 ? int.Parse(changes[1]) : -int.Parse(changes[1]));
                locations[fromLocation] = (x, y);
            }
        }

        if (parts.Contains("between"))
        {
            string name = parts[0];
            string location1 = parts[3];
            string location2 = parts[5];

            if (locations.ContainsKey(location1) && locations.ContainsKey(location2))
            {
                int x = (locations[location1].X + locations[location2].X) / 2;
                int y = (locations[location1].Y + locations[location2].Y) / 2;
                locations[name] = (x, y);
            }

            if (locations.ContainsKey(name) && locations.ContainsKey(location1))
            {
                int x = 2 * locations[name].X - locations[location1].X;
                int y = 2 * locations[name].Y - locations[location1].Y;
                locations[location2] = (x, y);
            }

            if (locations.ContainsKey(name) && locations.ContainsKey(location2))
            {
                int x = 2 * locations[name].X - locations[location2].X;
                int y = 2 * locations[name].Y - locations[location2].Y;
                locations[location1] = (x, y);
            }
        }
    }

    finalCount = locations.Count;
}
while (finalCount > initialCount);

Console.WriteLine($"Part 1 solution: {locations["SHOVEL"]}");

// Part 2

bool asd = locations.ContainsKey("X");
bool dsa = locations.ContainsKey("FRJKTS");

Console.WriteLine();

