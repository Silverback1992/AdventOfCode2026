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
                int x = locations[name].X - int.Parse(changes[0]);
                int y = locations[name].Y - int.Parse(changes[1]);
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

var expressions = new List<Location>();

foreach (var line in lines)
{
    var parts = line.Split(" ");

    string name = parts[0];

    if (locations.ContainsKey(name))
    {
        continue;
    }

    if (parts.Contains("from"))
    {
        string fromLocation = parts[4];

        var location1 = new Location()
        {
            Name = name,
            OtherLocation = fromLocation,
            Plus = (int.Parse(parts[2].Split(",")[0]), int.Parse(parts[2].Split(",")[1]))
        };

        location1.Counter++;

        expressions.Add(location1);

        var location2 = new Location()
        {
            Name = fromLocation,
            OtherLocation = name,
            Plus = (-1 * int.Parse(parts[2].Split(",")[0]), -1 * int.Parse(parts[2].Split(",")[1]))
        };

        location2.Counter++;

        expressions.Add(location2);
    }
}

foreach (var line in lines)
{
    var parts = line.Split(" ");

    if (parts.Contains("between"))
    {
        string name = parts[0];
        string location1 = parts[3];
        string location2 = parts[5];

        if (locations.ContainsKey(name) && !locations.ContainsKey(location1) && !locations.ContainsKey(location2))
        {
            if (!expressions.Any(e => e.Name == location1))
            {
                continue;
            }

            if (!expressions.Any(e => e.Name == location2))
            {
                continue;
            }

            var loc1 = expressions.First(e => e.Name == location1);
            var loc2 = expressions.First(e => e.Name == location2);

            if (loc1.OtherLocation != loc2.OtherLocation)
            {
                continue;
            }

            (int X, int Y) plus = ((loc1.Plus.X + loc2.Plus.X) / 2, (loc1.Plus.Y + loc2.Plus.Y) / 2);
            var coordinates = (locations[name].X + plus.X, locations[name].Y + plus.Y);

            locations.Add(loc1.OtherLocation, coordinates);

            Console.WriteLine();
        }

        if (locations.ContainsKey(location1) && !locations.ContainsKey(name) && !locations.ContainsKey(location2))
        {
            if (!expressions.Any(e => e.Name == name))
            {
                continue;
            }

            if (!expressions.Any(e => e.Name == location2))
            {
                continue;
            }

            var loc1 = expressions.First(e => e.Name == name);
            var loc2 = expressions.First(e => e.Name == location2);

            if (loc1.OtherLocation != loc2.OtherLocation)
            {
                continue;
            }

            //(int X, int Y) plus = ((loc1.Plus.X + loc2.Plus.X) / 2, (loc1.Plus.Y + loc2.Plus.Y) / 2);
            //var coordinates = (locations[name].X + plus.X, locations[name].Y + plus.Y);

            //locations.Add(loc1.OtherLocation, coordinates);

            Console.WriteLine();
        }

        if (locations.ContainsKey(location2) && !locations.ContainsKey(location1) && !locations.ContainsKey(name))
        {
            if (!expressions.Any(e => e.Name == name))
            {
                continue;
            }

            if (!expressions.Any(e => e.Name == location1))
            {
                continue;
            }

            var loc1 = expressions.First(e => e.Name == name);
            var loc2 = expressions.First(e => e.Name == location1);

            if (loc1.OtherLocation != loc2.OtherLocation)
            {
                continue;
            }

            //(int X, int Y) plus = ((loc1.Plus.X + loc2.Plus.X) / 2, (loc1.Plus.Y + loc2.Plus.Y) / 2);
            //var coordinates = (locations[name].X + plus.X, locations[name].Y + plus.Y);

            //locations.Add(loc1.OtherLocation, coordinates);

            Console.WriteLine();
        }
    }
}

Console.WriteLine();

class Location
{
    public required string Name { get; set; }
    public required string OtherLocation { get; set; }
    public int Counter { get; set; } = 0;
    public (int X, int Y) Plus { get; set; }
}
