using System.Globalization;
using System.Linq;
using Humanizer;

const int N = 7;
CultureInfo uk = new("uk-UA");

if (args.Length == 0)
{
    Console.Error.WriteLine("використання: dotnet run -- Категорія=сума ...");
    return 2;
}

Dictionary<string, List<int>> expenses = new(StringComparer.OrdinalIgnoreCase);
int processed = 0;
int rejected = 0;

foreach (string raw in args)
{
    try
    {
        var (category, amount) = ParseExpense(raw);

        if (!expenses.TryGetValue(category, out var list))
        {
            list = new();
            expenses.Add(category, list);
        }

        list.Add(amount);
    }
    catch (ArgumentOutOfRangeException ex)
    {
        Console.Error.WriteLine($"відхилено (діапазон): \"{raw}\" ({ex.ParamName})");
        rejected++;
    }
    catch (FormatException)
    {
        Console.Error.WriteLine($"відхилено (формат): \"{raw}\"");
        rejected++;
    }
    finally
    {
        processed++;
    }
}

List<string> categoriesSort = [.. expenses.Keys];
HashSet<string> largeCategories = new(StringComparer.OrdinalIgnoreCase);
int totalSum = 0;

categoriesSort.Sort(StringComparer.OrdinalIgnoreCase);

foreach (string category in categoriesSort)
{
    int record = expenses[category].Count;
    int sum = expenses[category].Sum();

    Console.WriteLine($"{category,-12} {record,2} {sum,6} {sum.ToWords(uk)}");

    totalSum += sum;
    if (sum >= 100 + N * 5) largeCategories.Add(category);
}

Console.WriteLine($"Великі (>= {100 + N * 5}): {string.Join(", ", largeCategories)}");
Console.WriteLine($"Разом: {totalSum} грн ({totalSum.ToWords(uk)})");
Console.WriteLine($"Оброблено: {processed}, прийнято: {processed - rejected}, відхилено: {rejected}");

if (rejected > 0) return 1;

return 0;

static (string Category, int Amount) ParseExpense(string raw)
{
    ArgumentException.ThrowIfNullOrWhiteSpace(raw);
    string[] parts = raw.Split('=', 2);

    if(parts.Length != 2) throw new FormatException("У тексті не було символу \'=\'");

    string category = parts[0].Trim();
    if (category.Length == 0) throw new FormatException("Категорія порожня");

    int amount = int.Parse(parts[1].Trim(), CultureInfo.InvariantCulture);

    ArgumentOutOfRangeException.ThrowIfNegativeOrZero(amount);

    return (category, amount);
}