using System.Text;

int n = 30;
int k = 434991989;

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

