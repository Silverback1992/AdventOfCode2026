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

//var outMostConnections = new Dictionary<string, HashSet<string>>();

//while (!outMostConnections.ContainsKey("2026")) { 
//}

var edgesToCheck = new Queue<string>();
edgesToCheck.Enqueue("1");
bool found = false;
int routeLength = 1;

while (edgesToCheck.Count > 0)
{
    var edge = edgesToCheck.Dequeue();
    var connections = edges[edge];

    foreach (var connection in connections)
    {
        if (connection == "2026")
        {
            found = true;
            break;
        }

        if (!edgesToCheck.Contains(connection))
        {
            edgesToCheck.Enqueue(connection);
        }
    }

    if (found)
    {
        break;
    }
}

//var connectionsFrom1To2026 = LengthCalculator(edges, "1", "2026", 0);

Console.WriteLine();

//static int LengthCalculator(Dictionary<string, HashSet<string>> edges, string edge, string target, int routeLength)
//{
//    var connections = edges[edge];
//    routeLength++;

//    //if (!connections.Contains(target))
//    //{
//    //    foreach (var connection in connections)
//    //    {
//    //        LengthCalculator(edges, connection, target, routeLength);
//    //    }
//    //}

//    foreach (var connection in connections)
//    {
//        if (connection == target)
//        {
//            return routeLength;
//        }

//        LengthCalculator(edges, connection, target, routeLength);
//    }

//    return routeLength;
//}
