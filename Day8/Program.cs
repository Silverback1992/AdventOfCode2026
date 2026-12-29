string seed = "jshtfdmc";
int passwordStart = 1345;
int passwordLength = 16;

// Part 1

int cutLength = 1;

for (var i = 0; i < seed.Length; i++)
{
    if (seed.Length >= passwordStart + passwordLength)
    {
        break;
    }

    var toBeAdded = seed.Substring(i, cutLength).Reverse();
    seed += new string([.. toBeAdded]);
    cutLength++;
}

Console.WriteLine($"Part 1 solution: {seed.Substring(passwordStart - 1, passwordLength)}");
