var lines = await File.ReadAllLinesAsync("input.txt");
char tree = '#';

// Part 1
int numberOfSquaresPart1 = 0;

for (int i = 0; i < lines.Length; i++)
{
    for (int j = 0; j < lines[i].Length; j++)
    {
        if (lines[i][j] != tree)
        {
            continue;
        }

        for (int k = j + 1; k < lines[i].Length; k++)
        {
            int side = k - j;

            if (i + side >= lines.Length)
            {
                break;
            }

            if (lines[i][k] == tree &&
                lines[i + side][j] == tree &&
                lines[i + side][k] == tree)
            {
                numberOfSquaresPart1++;
            }
        }
    }
}

Console.WriteLine($"Part 1 solution: {numberOfSquaresPart1}");

// Part 2

int numberOfSquaresPart2 = 0;

for (int i = 0; i < lines.Length; i++)
{
    for (int j = 0; j < lines[i].Length; j++)
    {
        if (lines[i][j] != tree)
        {
            continue;
        }

        for (int k = j + 1; k < lines[i].Length; k++)
        {
            int side = k - j;

            if (i + side >= lines.Length)
            {
                break;
            }

            if (lines[i][k] == tree &&
                lines[i + side][j] == tree &&
                lines[i + side][k] == tree)
            {
                numberOfSquaresPart2++;
            }
        }

        for (int k = i + 1; k < lines.Length; k++)
        {
            for (int l = j + 1; l < lines[k].Length; l++)
            {
                if (lines[k][l] != tree)
                {
                    continue;
                }

                var dimensions = (x: l - j, y: k - i);

                if (k + dimensions.x >= lines.Length)
                {
                    break;
                }

                if (j - dimensions.y < 0)
                {
                    break;
                }

                if (lines[k + dimensions.x][l - dimensions.y] == tree &&
                    lines[i + dimensions.x][j - dimensions.y] == tree)
                {
                    numberOfSquaresPart2++;
                }
            }
        }
    }
}

Console.WriteLine($"Part 2 solution: {numberOfSquaresPart2}");
