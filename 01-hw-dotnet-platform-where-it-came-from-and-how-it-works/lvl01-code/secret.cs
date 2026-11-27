int n = 1; // ваш номер у списку
string key = $"HW1-{n:D2}-{n * 37 % 1000:D3}";

Console.Write("Ключ: ");
string? input = Console.ReadLine();
Console.WriteLine(Check(input, key) ? "Прийнято" : "Відхилено");

static bool Check(string? candidate, string expected)
{
    string normalized = (candidate ?? "").Trim().ToUpper();
    return normalized == expected;
}
