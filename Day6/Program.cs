var lines = await File.ReadAllLinesAsync("input.txt");

var edgesAndConnections = lines.Select(x => x.Split("-")).Select(x => (Edge: x[0], Connections: x[1].Split(",")));

var edges = new Dictionary<string, HashSet<string>>();

foreach (var (edge, connections) in edgesAndConnections)
{
    if (!edges.ContainsKey(edge))
    {
        edges[edge] = [];
    }

    foreach (var connection in connections)
    {
        edges[edge].Add(connection);

        if (!edges.ContainsKey(connection))
        {
            edges[connection] = [];
        }

        edges[connection].Add(edge);
    }
}

// Part 1

var outerSquare = edges.Where(x => x.Value.Count < 4).ToDictionary(x => x.Key, x => x.Value);
Dictionary<string, HashSet<string>> innerSquare = [];
var visited = outerSquare.Keys.ToHashSet();

int count = outerSquare.Count;

while (count > 1)
{
    innerSquare = [];

    foreach (var (edge, connections) in outerSquare)
    {
        foreach (var connection in connections)
        {
            if (visited.Contains(connection))
            {
                continue;
            }

            if (!innerSquare.ContainsKey(connection))
            {
                innerSquare[connection] = edges[connection];
            }
        }
    }

    count = innerSquare.Count;
    outerSquare = innerSquare;
    visited.UnionWith(innerSquare.Keys);
}

Console.WriteLine($"Part 1 solution: {innerSquare.Keys.First()}");

// Part 2

int lengthFrom1To2026 = FindLength(edges, "1", "2026");
int lengthFrom2To2026 = FindLength(edges, "2", "2026");
int lengthFrom3To2026 = FindLength(edges, "3", "2026");

var possibleCoordinates1 = FindPossibleCoordinates(lengthFrom1To2026, 47, 30);
var possibleCoordinates2 = FindPossibleCoordinates(lengthFrom2To2026, 29, 59);
var possibleCoordinates3 = FindPossibleCoordinates(lengthFrom3To2026, 56, 35);

var result = possibleCoordinates1.Intersect(possibleCoordinates2).Intersect(possibleCoordinates3);

Console.WriteLine();

static int FindLength(Dictionary<string, HashSet<string>> edges, string startEdge, string targetEdge)
{
    bool found = false;
    int finalLength = 0;
    var checkedEdges = new HashSet<string>();
    var edgesToCheck = new Queue<(string edge, int length)>();
    edgesToCheck.Enqueue((startEdge, 0));

    while (edgesToCheck.Count > 0)
    {
        var (edge, length) = edgesToCheck.Dequeue();
        var connections = edges[edge];

        foreach (var connection in connections)
        {
            if (connection == targetEdge)
            {
                found = true;
                finalLength = length + 1;
                break;
            }

            checkedEdges.Add(edge);

            if (!checkedEdges.Contains(connection))
            {
                edgesToCheck.Enqueue((connection, length + 1));
            }
        }

        if (found)
        {
            break;
        }
    }

    return finalLength;
}

static HashSet<string> FindPossibleCoordinates(int length, int x, int y)
{
    int from = 1;
    int to = length - 1;
    var possibleCoordinates = new HashSet<string>();

    while (from != length - 1)
    {
        possibleCoordinates.Add($"{x + from},{y + to}");
        possibleCoordinates.Add($"{x - from},{y - to}");
        possibleCoordinates.Add($"{x + from},{y - to}");
        possibleCoordinates.Add($"{x - from},{y + to}");

        from++;
        to--;
    }

    return possibleCoordinates;
}
