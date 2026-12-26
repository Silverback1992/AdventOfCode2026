

var lines = await File.ReadAllLinesAsync("input.txt");

// Part 1

var dict = new Dictionary<string, int>();

foreach (var line in lines)
{
    if (dict.ContainsKey(line))
    {
        dict[line]++;
        continue;
    }

    dict[line] = 1;
}

int part1Result = dict.OrderByDescending(x => x.Value).Take(3).Aggregate(1, (a, b) => a * int.Parse(b.Key));

Console.WriteLine($"Part 1 solution: {part1Result}");

// Part 2

int part2Result = dict.OrderBy(x => x.Value).Take(3).Aggregate(1, (a, b) => a * int.Parse(b.Key));

Console.Write($"Part 2 solution: {part2Result}");

Console.ReadKey();
