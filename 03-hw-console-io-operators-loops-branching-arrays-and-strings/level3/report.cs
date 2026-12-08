using System.Globalization;
using System.Text;

//1. Введення:
var culture = new CultureInfo("uk-UA");
CultureInfo.CurrentCulture = culture;

const int N = 7;
string[] names = new string[10];
int[][] marks = new int[10][];

int count = 0;

while (count < names.Length)
{
    Console.Write("Введіть рядок формату \"Прізвище;Ім'я;оцінки через кому...\": ");
    string? input = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(input)) break;

    //4. Навмисна помилка:
    if (input == "boom" && count > 0)
    {
        int sum = 0;
        for (int i = 0; i <= marks[0].Length; i++)
        {
            sum += marks[0][i];
        }
    }
    //==================================

    string[] inputParts = input.Split(';', StringSplitOptions.TrimEntries);

    if (inputParts.Length != 3 || string.IsNullOrEmpty(inputParts[0]) || string.IsNullOrEmpty(inputParts[1]))
    {
        Console.Error.WriteLine($"ПРОПУЩЕНО: \"{input}\"");
        continue;
    }

    string[] markStringsInput = inputParts[2].Split(',', StringSplitOptions.TrimEntries);
    marks[count] = new int[markStringsInput.Length];
    bool isValid = true;
    
    for (int i = 0; i < markStringsInput.Length; i++)
    {
        if (!int.TryParse(markStringsInput[i], out marks[count][i]))
        {
            isValid = false;
            break;
        }
    }

    if (!isValid)
    {
        marks[count] = null;
        Console.Error.WriteLine($"ПРОПУЩЕНО: \"{input}\"");
        continue;
    }

    names[count] = $"{inputParts[0]} {inputParts[1][0]}.";

    count++;
}

//2. Звіт:
var table = new StringBuilder();
table.AppendLine("""
================================
            ОЦІНКИ:
================================
ПРІЗВІЩЕ ІМ'Я |O.|СЕРЕД.|РІВЕНЬ
""");


for (int i = 0; i < count; i++)
{
    double average = marks[i].Average();

    string level = average switch
    {
        >= 10.5 + N % 3 => "високий",
        >= 7 => "достатній",
        _ => "потрібна допомога"
    };

    table.AppendLine($"{names[i],-12} {marks[i].Length,3} {average,7:F2} {level}");
}    
Console.WriteLine(table);

//3. Замір:
int size = 2000 + N * 100;

long beforeConcatenation = GC.GetAllocatedBytesForCurrentThread();
string s = "";
for (int i = 0; i < size; i++)
{
    s += "x";
}
long afterСoncatenation =  GC.GetAllocatedBytesForCurrentThread() - beforeConcatenation;

long beforeBuilder = GC.GetAllocatedBytesForCurrentThread();
var sBuilder = new StringBuilder();
for (int i = 0; i < size; i++)
{
    sBuilder.Append("x");
}
long afterBuilder =  GC.GetAllocatedBytesForCurrentThread() - beforeBuilder;

Console.WriteLine("""
=====================================
  ВИМІРУВАННЯ ПАМ'ЯТІ 2700 символів
=====================================
""");
Console.WriteLine($"Конкатинація: {afterСoncatenation:N0}");
Console.WriteLine($"StringBuilder: {afterBuilder:N0}");