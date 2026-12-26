// Part 1

string waypoints = "roygbv";
string input = "ggrrogvobgovroggbvrbgvogbbbgrbrbrbrbgoorggborbvbgggvrrbvovgboggbbororgrbovgbrrorrobrrobvrvrrgrbbbbrggorbrrggggrgobrvrgrggrorggrrgrrggrrrogorrrrrbobrrobrorvrovggvgobbrgrbogbrvrgobbbbrrgovrrbgrvvgvbggrrrrgbvggogorbrvrrobbrrrgvggogrogbboorrbbrbbbrgrrbrgorborrbvrrbrvbrrborbbrrvrrbbobrvbbgbrovrggogrrgbgvoobrbbrgborbgrvvgrrogrvgbobvvbvbgrgrggrobororooorrogrbgbobrvorgbroobbovrrrrbvrbbbbgrbrrrrogrgboobbbrrborgbboobgroorgorbrggogorvbbrgggvbrbvvbrbvrbbggbggrrrgorrgrooggbobbbovrgborgrbrobrogbbbbrrovggvbrbrovbbrggvrvbvrbbgrovrgggbbvoooggggggbobboorobrbvgrgroovoobrvgrrorgboorovbobbvobrgrobrrrrbgrgrbrbobbbrrovrvoogbvgrorvggogbrgrgvbvgobggrbgrbogrbobobgrggrrrgborggoobbovrgbobbvororbgggrbgbbbbobobborovbrbbbvgrrgobrorbbrboggvbbgbrbogvogorvrvrgovgrggrrvvgrggbgbborbrborbrbggogrbrgbgbvbbgorrrbovbbgogrgrroborborvgbrrgvggbrbgrgbbrrrroggbvobrbrgobgrrgvggrborrrvrgobrrgobvggvbobgbrrbgoogobgvobbrbovobgorrgbbgbbgrrrvbvbgrovgrrbovovgrrgogrvboroorvrbrbrorbgrrbrrobbovgvrrborrgvbbroorggvoggrgbrbggrgbbvggrgrgrbvoogrgrbrvgbvbovbgborrr";

var total = CalculateTotalDistance(waypoints, input);

Console.WriteLine($"Part 1 solution: {total}");

// Part 2

var dict = new Dictionary<char, int>()
{
    { 'r', 0 },
    { 'v', 0 },
    { 'b', 0 },
    { 'g', 0 },
    { 'y', 0 },
    { 'o', 0 }
};

foreach (var c in input)
{
    dict[c]++;
}

string newInput = dict.Select(x => new string(x.Key, x.Value)).Aggregate((a, b) => a + b);

var total2 = CalculateTotalDistance(waypoints, newInput);

Console.WriteLine($"Part 2 solution: {total2}");

static int CalculateTotalDistance(string waypoints, string input)
{
    int pos = 1;
    int distance = 1;
    int total = 0;

    foreach (var c in input)
    {
        while (waypoints[pos] != c)
        {
            pos = (pos + 1) % waypoints.Length;
            distance++;
        }

        total += distance;
        distance = 1;
        pos = (pos + 1) % waypoints.Length;
    }

    return total;
}
