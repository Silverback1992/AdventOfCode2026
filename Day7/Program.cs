var lines = await File.ReadAllLinesAsync("input.txt");

var locations = new Dictionary<string, (int X, int Y)>();

while (!locations.ContainsKey("SHOVEL"))
{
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
            string fromLocation = parts[4];

            if (locations.ContainsKey(fromLocation))
            {
                string name = parts[0];
                var changes = parts[2].Split(",");
                int x = locations[fromLocation].X + int.Parse(changes[0]);
                int y = locations[fromLocation].Y + int.Parse(changes[1]);

                locations[name] = (x, y);
            }
        }

        if (parts.Contains("between"))
        {
            string location1 = parts[3];
            string location2 = parts[5];

            if (locations.ContainsKey(location1) && locations.ContainsKey(location2))
            {
                string name = parts[0];

                int x = (locations[location1].X + locations[location2].X) / 2;
                int y = (locations[location1].Y + locations[location2].Y) / 2;
                locations[name] = (x, y);
            }
        }
    }
}

Console.WriteLine($"Part 1 solution: {locations["SHOVEL"]}");

