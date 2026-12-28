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

var fixCoordinatedOnes = new Dictionary<string, (int, int)>
{
    ["1"] = (47, 30),
    ["2"] = (29, 59),
    ["3"] = (56, 35)
};

var orderedEdges = edges.Keys.OrderByDescending(x => int.Parse(x)).ToList();

while (fixCoordinatedOnes.ContainsKey("2026") == false)
{
    for(int i = 0; i < orderedEdges.Count; i++)
    {
        var edgeId = orderedEdges[i];
        if (fixCoordinatedOnes.ContainsKey(edgeId))
        {
            continue;
        }

        var lengths = new Dictionary<string, int>();

        foreach (var (edge, coordinates) in fixCoordinatedOnes)
        {
            lengths.Add(edge, FindLength(edges, edge, edgeId));
        }

        var intersection = new HashSet<string>();

        foreach (var length in lengths)
        {
            var (x, y) = fixCoordinatedOnes[length.Key];
            var possibleCoordinates = FindPossibleCoordinates(length.Value, x, y);

            if (intersection.Count == 0)
            {
                intersection = possibleCoordinates;
            }
            else
            {
                intersection.IntersectWith(possibleCoordinates);
            }
        }

        if (intersection.Count == 1)
        {
            var coordinates = intersection.First().Split(",");
            fixCoordinatedOnes.Add(edgeId, (int.Parse(coordinates[0]), int.Parse(coordinates[1])));
            i = -1;

            if (edgeId == "2026")
            {
                break;
            }
        }
    }
}

Console.WriteLine($"Part 2 solution: {fixCoordinatedOnes["2026"]}");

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

        if (checkedEdges.Contains(edge))
        {
            continue;
        }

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
            edgesToCheck.Enqueue((connection, length + 1));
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
    int from = 0;
    int to = length;

    var possibleCoordinates = new HashSet<string>();

    while (from <= length)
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
