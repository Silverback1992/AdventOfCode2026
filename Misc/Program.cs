using System.Text;

int n = 30;
int k = 434991989;
int currentRow = 1;

// Naive(n, k);

Solution(0, n, k, currentRow);


static int Solution(int treeNode, int n, int k, int currentRow)
{
    if (currentRow == n)
    {
        Console.WriteLine($"Solution: {treeNode}");
        return treeNode;
    }

    if (treeNode == 0)
    {
        Solution(0, n, k, currentRow + 1);
        Solution(1, n, k, currentRow + 1);
    }

    if (treeNode == 1)
    {
        Solution(1, n, k, currentRow + 1);
        Solution(0, n, k, currentRow + 1);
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

