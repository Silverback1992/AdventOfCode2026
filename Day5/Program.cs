string buttons = "[*8] [8] [oct] [/2] [*9] [1->9] [0->9] [bksp] [2]";

string[] buttonArray = buttons.Split(" ");

// Part 1

var possibleValues = new HashSet<int>();

foreach (var button1 in buttonArray)
{
    possibleValues.Add(AddSequence(button1));

    foreach (var button2 in buttonArray)
    {
        possibleValues.Add(AddSequence(button1, button2));

        foreach (var button3 in buttonArray)
        {
            possibleValues.Add(AddSequence(button1, button2, button3));
        }
    }
}

Console.WriteLine($"Part 1 solution: {possibleValues.Sum()}");

// Part 2

var possibleValues2 = new HashSet<int>();

foreach (var button in buttonArray)
{
    int value = AddSequence(button);

    possibleValues2.Add(value);

    RecursionMaybe(possibleValues2, value, buttonArray);
}

Console.WriteLine($"Part 2 solution: {possibleValues2.Sum()}");

static void RecursionMaybe(HashSet<int> possibleValues2, int value, string[] buttonArray)
{
    foreach (var button in buttonArray)
    {
        int newValue = Calculate(value, button);

        if (newValue > 9999)
        {
            continue;
        }

        if (possibleValues2.Contains(newValue))
        {
            continue;
        }

        possibleValues2.Add(newValue);

        RecursionMaybe(possibleValues2, newValue, buttonArray);
    }
}

// Claude's solution for part 2 with Queue

var seen = new HashSet<int> { 0 };
var todo = new Queue<int>();
todo.Enqueue(0);

while (todo.Count > 0)
{
    int value = todo.Dequeue();

    foreach (var button in buttonArray)
    {
        int newValue = Calculate(value, button);

        if (newValue <= 9999 && seen.Add(newValue))
        {
            todo.Enqueue(newValue);
        }
    }
}

Console.WriteLine($"Part 2 solution: {seen.Sum()}");

static int AddSequence(params string[] buttons)
{
    int value = 0;

    foreach (var button in buttons)
    {
        value = Calculate(value, button);
    }

    return value;
}

static int Calculate(int value, string button)
{
    return button switch
    {
        "[*8]" => Multiply(value, 8),
        "[8]" => Append(value, 8),
        "[9]" => Append(value, 9),
        "[oct]" => Octal(value),
        "[/2]" => Division(value, 2),
        "[*9]" => Multiply(value, 9),
        "[1->9]" => Replace(value, 1, 9),
        "[0->9]" => Replace(value, 0, 9),
        "[bksp]" => Bksp(value),
        "[2]" => Append(value, 2),
        _ => throw new ArgumentException("Invalid button"),
    };
}

static int Bksp(int value)
{
    string valueStr = value.ToString();

    if (valueStr.Length == 1)
    {
        return 0;
    }

    return int.Parse(valueStr.Substring(0, valueStr.Length - 1));
}

static int Division(int value, int divisor)
{
    return value / divisor;
}

static int Multiply(int value, int multiplier)
{
    return value * multiplier;
}

static int Append(int value, int appendValue)
{
    return value * 10 + appendValue;
}

static int Replace(int value, int toBeReplaced, int replacement)
{
    string valueStr = value.ToString();
    string replacedStr = valueStr.Replace(toBeReplaced.ToString(), replacement.ToString());
    return int.Parse(replacedStr);
}

static int Octal(int value)
{
    if (value == 0)
    {
        return 0;
    }

    var remainders = new List<int>();

    while (value != 0)
    {
        remainders.Add(value % 8);
        value = value / 8;
    }

    remainders.Reverse();

    return remainders.Aggregate((a, b) => a * 10 + b);
}
