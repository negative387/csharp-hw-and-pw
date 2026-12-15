#:package Humanizer.Core@3.0.10
#:package Humanizer.Core.uk@3.0.10

using System.Globalization;
using Humanizer;

const int N = 7; // ваш номер у списку
CultureInfo uk = new("uk-UA");

// NuGet: Humanizer.Core + Humanizer.Core.uk (лекція 16)
Console.WriteLine($"число: {(12 + N).ToWords(uk)}");
Console.WriteLine($"час:   {TimeSpan.FromMinutes(65 + N * 5).Humanize(2, uk)}");

// List<T> + кортеж (лекції 15 і 18)
List<int> list = [];
var (count, capacity, resizes) = FillAndMeasure(list, 10 + N % 7);
Console.WriteLine($"List: Count = {count}, Capacity = {capacity}, розширень = {resizes}");

// Dictionary<string, int> + out TryGetValue (лекції 15 і 18)
Dictionary<string, int> prices = new(StringComparer.OrdinalIgnoreCase)
{
    ["кава"] = 65 + N,
    ["чай"] = 45 + N,
};
bool hasCoffee = prices.TryGetValue("КАВА", out int coffeePrice);
bool hasMatcha = prices.TryGetValue("матча", out int matchaPrice);
Console.WriteLine($"TryGetValue(\"КАВА\") = {hasCoffee}, price = {coffeePrice}");
Console.WriteLine($"TryGetValue(\"матча\") = {hasMatcha}, price = {matchaPrice}");

// HashSet<string> + ref (лекції 15 і 18)
string[] rawTags = ["C#", "nuget", "c#", "LINQ", "NuGet"];
int duplicates = 0;
HashSet<string> tags = Deduplicate(rawTags, ref duplicates);
Console.WriteLine($"HashSet: {tags.Count} шт. [{string.Join(", ", tags)}], дублікатів = {duplicates}");

// try / catch / finally (лекція 17)
RunDivide(100, N + 4);
RunDivide(100, 0);

static (int Count, int Capacity, int Resizes) FillAndMeasure(List<int> target, int n)
{
    int lastCap = target.Capacity, resizes = 0;
    for (int i = 1; i <= n; i++)
    {
        target.Add(i);
        if (target.Capacity != lastCap)
        {
            lastCap = target.Capacity;
            resizes++;
        }
    }
    return (target.Count, target.Capacity, resizes);
}

static HashSet<string> Deduplicate(string[] items, ref int duplicates)
{
    HashSet<string> set = new(StringComparer.OrdinalIgnoreCase);
    foreach (string item in items)
    {
        if (!set.Add(item))
            duplicates++;
    }
    return set;
}

static int SafeDivide(int total, int parts)
{
    ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(parts, 0);
    return total / parts;
}

static void RunDivide(int total, int parts)
{
    Console.Write($"SafeDivide({total}, {parts}) = ");
    try
    {
        Console.Write(SafeDivide(total, parts));
    }
    catch (ArgumentOutOfRangeException ex)
    {
        Console.Write($"{ex.GetType().Name} ({ex.ParamName})");
    }
    finally
    {
        Console.WriteLine(" [finally]");
    }
}
