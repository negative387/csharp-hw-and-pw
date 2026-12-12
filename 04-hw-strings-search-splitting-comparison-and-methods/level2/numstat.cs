using System.Globalization;

var culture = new CultureInfo("uk-UA");
CultureInfo.CurrentCulture = culture;

const int N = 7;
int minValue = N % 5;
int[] values = new int[args.Length];
int count = 0;
int skippedCount = 0;
string? environmentTitle = Environment.GetEnvironmentVariable("NUMSTAT_TITLE");
string title = string.IsNullOrWhiteSpace(environmentTitle) ? "Статистика" : environmentTitle;

foreach (string arg in args)
{
    if (arg.StartsWith("--min="))
    {
        string minValueString = arg.Substring("--min=".Length);
        if (TryParseInt(minValueString, out int minValueParse))
        {
            minValue = minValueParse;
            continue;
        }
    }

    if(TryParseInt(arg, out int value))
    {
        values[count] = value;
        count++;
        continue;
    }

    Console.Error.WriteLine($"Пропущено: \"{arg}\"");
    skippedCount++;
}

Array.Resize(ref values, count);
values = Filter(values, minValue);

if (values.Length == 0) 
{
    Console.Error.WriteLine($"Немає чисел для обробки");
    return 2;
}

(int Count, int Min, int Max, double Average) analyze = Analyze(values);

Console.WriteLine($"{title}: поріг {minValue}, прочитано {count}, відібрано {values.Length}");
Console.WriteLine($"{"Мінімум",-10}{analyze.Min,8}");
Console.WriteLine($"{"Максимум",-10}{analyze.Max,8}");
Console.WriteLine($"{"Середнє",-10}{analyze.Average,8:F2}");

if (skippedCount != 0) return 1;

return 0;


static bool TryParseInt(string text, out int value)
{
    return int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out value);
}

static int[] Filter(int[] items, int min)
{
    int[] result = new int[items.Length];
    int count = 0;

    foreach (var item in items)
    {
        if (item >= min)
        {
            result[count] = item;
            count++;
        }
    }
    Array.Resize(ref result, count);
    return result;
}

static (int Count, int Min, int Max, double Average) Analyze(int[] items)
{
    int count = 0;
    int min = items[0];
    int max = items[0];;
    double average = 0;

    foreach (var item in items)
    {
        if (item < min) min = item;
        if (item > max) max = item;
        count++;
        average += item;
    }
    average /= items.Length;

    return (count, min, max, average);
}