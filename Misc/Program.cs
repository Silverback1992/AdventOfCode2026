using System.Text;

int n = 4;
int k = 6;
int currentRow = 1;
int currentIndex = 1;

// Naive(n, k);

Solution(0, n, k, currentRow, currentIndex);


static void Solution(int treeNode, int n, int k, int currentRow, int currentIndex)
{
    if (currentRow == n)
    {
        currentIndex++;

        if (currentIndex == k)
        {
            Console.WriteLine($"Solution: {treeNode}");
            return;
        }
    }

    if (treeNode == 0)
    {
        if (currentRow == n)
        {
            Solution(0, n, k, currentRow, currentIndex);
            Solution(1, n, k, currentRow, currentIndex);
        }

        if (currentRow < n)
        {
            Solution(0, n, k, currentRow + 1, currentIndex);
            Solution(1, n, k, currentRow + 1, currentIndex);
        }
    }

    if (treeNode == 1)
    {
        if (currentRow == n)
        {
            Solution(0, n, k, currentRow, currentIndex);
            Solution(1, n, k, currentRow, currentIndex);
        }

        if (currentRow < n)
        {
            Solution(1, n, k, currentRow + 1, currentIndex);
            Solution(0, n, k, currentRow + 1, currentIndex);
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

