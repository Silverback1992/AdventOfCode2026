using System.Text;

int n = 10;
int k = 300;
int currentRow = 1;
int minK = 1;
int maxK = (int)Math.Pow(2, n - 1);

// Naive(n, k);

int solution = Solution(0, n, k, currentRow, minK, maxK);

Console.WriteLine(solution);


static int Solution(int treeNode, int n, int k, int currentRow, int minK, int maxK)
{
    if (currentRow == n)
    {
        return treeNode;
    }

    if (treeNode == 0)
    {
        if (k < minK + (maxK - minK + 1) / 2)
        {
            maxK = maxK - (int)Math.Pow(2, n - currentRow - 1);
            return Solution(0, n, k, currentRow + 1, minK, maxK);
        }
        else
        {
            minK = minK + (int)Math.Pow(2, n - currentRow - 1);
            return Solution(1, n, k, currentRow + 1, minK, maxK);
        }
    }
    else
    {
        if (k < minK + (maxK - minK + 1) / 2)
        {
            maxK = maxK - (int)Math.Pow(2, n - currentRow - 1);
            return Solution(1, n, k, currentRow + 1, minK, maxK);
        }
        else
        {
            minK = minK + (int)Math.Pow(2, n - currentRow - 1);
            return Solution(0, n, k, currentRow + 1, minK, maxK);
        }
    }
}

static void Naive(int n, int k)
{
    var rows = new List<string>
    {
        "0"
    };

    int currentRow = 0;

    while (rows.Count != n)
    {
        var sb = new StringBuilder();

        foreach (var c in rows[currentRow])
        {
            if (c == '0')
            {
                sb.Append("01");
            }

            if (c == '1')
            {
                sb.Append("10");
            }
        }

        rows.Add(sb.ToString());
        currentRow++;
    }

    int solution = rows[n - 1][k - 1] - '0';

    Console.WriteLine($"Solution: {rows[n - 1][k - 1]}");
}

