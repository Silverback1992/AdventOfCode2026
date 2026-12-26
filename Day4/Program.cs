var lines = await File.ReadAllLinesAsync("input.txt");

// Part 1

int totalInstructions = 0;

foreach (var line in lines)
{
    for (int i = 1; i <= line.Length; i++)
    {
        if (IsPossible(line, i))
        {
            totalInstructions += i;
            break;
        }
    }
}

Console.WriteLine($"Part 1 solution: {totalInstructions}");

// Part 2

string barcode = String.Join("", lines);

int part2Instructions = 0;

for (int i = 1; i <= barcode.Length; i++)
{
    if (IsPossible(barcode, i))
    {
        part2Instructions = i;
        break;
    }
}

Console.WriteLine($"Part 2 solution: {part2Instructions}");

static bool IsPossible(string line, int numberOfInstructions)
{
    string instruction = line.Substring(0, numberOfInstructions);
    int j = 0;
    char wildCard = '?';

    for (int i = 0; i < line.Length; i++)
    {
        if (line[i] != wildCard && instruction[j] == wildCard)
        {
            instruction = instruction[..j] + line[i] + instruction[(j + 1)..];
        }

        if (line[i] != instruction[j] && line[i] != wildCard)
        {
            return false;
        }

        j++;

        if (j >= instruction.Length)
        {
            j = 0;
        }
    }

    return true;
}
