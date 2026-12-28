var lines = await File.ReadAllLinesAsync("input.txt");

var locations = new Dictionary<string, (int, int)>();

//var distinctLocations = lines.Select(line => line.Split(" ")[0]).Distinct();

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
                int x;
                int y;

                if (changes[0].Contains('+'))
                {
                    x = locations[fromLocation].Item1 + int.Parse(changes[0].Trim('+'));
                }
                else
                {
                    x = locations[fromLocation].Item1 - int.Parse(changes[0].Trim('-'));
                }

                if (changes[1].Contains('+'))
                {
                    y = locations[fromLocation].Item2 + int.Parse(changes[1].Trim('+'));
                }
                else
                {
                    y = locations[fromLocation].Item2 - int.Parse(changes[1].Trim('-'));
                }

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

                int x = (locations[location1].Item1 + locations[location2].Item1) / 2;
                int y = (locations[location1].Item2 + locations[location2].Item2) / 2;
                locations[name] = (x, y);
            }
        }
    }
}

Console.WriteLine($"Part 1 solution: {locations["SHOVEL"]}");

