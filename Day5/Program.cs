string buttons = "[*8] [8] [oct] [/2] [*9] [1->9] [0->9] [bksp] [2]";

string[] buttonArray = buttons.Split(" ");

var possibleValues = new HashSet<int>();

foreach (var button1 in buttonArray)
{
    AddSingle(button1, possibleValues);

    foreach (var button2 in buttonArray)
    {
        AddTwo(button1, button2, possibleValues);

        foreach (var button3 in buttonArray)
        {
            AddThree(button1, button2, button3, possibleValues);
        }
    }
}

Console.WriteLine($"Part 1 solution: {possibleValues.Sum()}");

static void AddSingle(string button, HashSet<int> possibleValues)
{
    int value = Calculate(0, button);

    possibleValues.Add(value);
}

static void AddTwo(string button1, string button2, HashSet<int> possibleValues)
{
    int value1 = Calculate(0, button1);
    value1 = Calculate(value1, button2);

    possibleValues.Add(value1);

    int value2 = Calculate(0, button2);
    value2 = Calculate(value2, button1);

    possibleValues.Add(value2);
}

static void AddThree(string button1, string button2, string button3, HashSet<int> possibleValues)
{
    int value1 = Calculate(0, button1);
    value1 = Calculate(value1, button2);
    value1 = Calculate(value1, button3);

    possibleValues.Add(value1);

    int value2 = Calculate(0, button1);
    value2 = Calculate(value2, button3);
    value2 = Calculate(value2, button2);

    possibleValues.Add(value2);

    int value3 = Calculate(0, button2);
    value3 = Calculate(value3, button1);
    value3 = Calculate(value3, button3);

    possibleValues.Add(value3);

    int value4 = Calculate(0, button2);
    value4 = Calculate(value4, button3);
    value4 = Calculate(value4, button1);

    possibleValues.Add(value4);

    int value5 = Calculate(0, button3);
    value5 = Calculate(value5, button1);
    value5 = Calculate(value5, button2);

    possibleValues.Add(value5);

    int value6 = Calculate(0, button3);
    value6 = Calculate(value6, button2);
    value6 = Calculate(value6, button1);

    possibleValues.Add(value6);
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
