using System.Text;

int n = 4;
int k = 6;
int currentRow = 1;
int minK = 1;
int maxK = (int)Math.Pow(2, n - 1);

// Naive(n, k);

Solution(0, n, k, currentRow, minK, maxK);


static void Solution(int treeNode, int n, int k, int currentRow, int minK, int maxK)
{
    if (currentRow == n)
    {
        Console.WriteLine($"Solution: {treeNode}");
        return;
    }

    if (treeNode == 0)
    {
        if (something)
        {
            maxK = maxK - (int)Math.Pow(2, n - currentRow);
            Solution(0, n, k, currentRow + 1, minK, maxK);
        }
        else
        {
            minK = minK + (int)Math.Pow(2, n - currentRow);
            Solution(1, n, k, currentRow + 1, minK, maxK);
        }
    }

    if (treeNode == 1)
    {
        Solution(1, n, k, currentRow + 1, minK, maxK);
        Solution(0, n, k, currentRow + 1, minK, maxK);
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

