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

var connectionsFrom1To2026 = CalculateFromTo(edges, "1", "2026");

Console.WriteLine();

static HashSet<string> CalculateFromTo(Dictionary<string, HashSet<string>> edges, string edge, string target)
{
    var visited = new HashSet<string>();

    if (edge != target)
    {
        var connections = edges[edge];

        foreach (var connection in connections)
        {
            CalculateFromTo(edges, connection, target);
        }
    }

    visited.Add(edge);

    return visited;
}
