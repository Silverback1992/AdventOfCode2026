using System.Text.RegularExpressions;

string seed = "jshtfdmc";
int passwordStart = 1345;
int passwordLength = 16;

// Part 1

string part1Solution = CreateFinalSeed(seed, passwordStart, passwordLength);
Console.WriteLine(Regex.Count(part1Solution, seed));

var dict = new Dictionary<string, int>();
dict = part1Solution
    .Select((c, i) => new { c, i })
    .GroupBy(x => x.c)
    .ToDictionary(g => g.Key.ToString(), g => g.Count());

foreach (var kvp in dict)
{
    Console.WriteLine($"Character: {kvp.Key}, Count: {kvp.Value}");
}

Console.WriteLine($"Part 1 solution: {part1Solution.Substring(passwordStart - 1, passwordLength)}");

// Part 2

long newPasswordStart = 100000000001345;

static string CreateFinalSeed(string seed, int passwordStart, int passwordLength)
{
    for (int i = 0; seed.Length < passwordStart + passwordLength; i++)
    {
        var toBeAdded = seed.Substring(i, i + 1).Reverse();
        seed += new string([.. toBeAdded]);
    }

    return seed;
}
