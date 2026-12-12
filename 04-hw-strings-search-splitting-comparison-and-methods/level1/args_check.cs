const int N = 7; // ваш номер у списку

// аргументи командного рядка (лекція 13)
Console.WriteLine($"args: {args.Length} шт.: [{string.Join("|", args)}]");

// ref і out (лекція 15)
int a = N + 3, b = 2 * N + 8;
Swap(ref a, ref b);
string first = args.Length > 0 ? args[0] : "-";
bool ok = int.TryParse(first, out int parsed);

// кортеж і params (лекція 15)
(int Min, int Max, int Sum) stats = Stats(N + 2, 9 - N % 4, 14, 3 + N % 5);
int[] marks = [N + 1, N + 2, N + 3];
Zero(marks);
int p = N + 1, q = N + 2;
Zero(p, q);

Console.WriteLine($"a = {a}, b = {b}");
Console.WriteLine($"TryParse(\"{first}\") = {ok}, parsed = {parsed}");
Console.WriteLine($"Min = {stats.Min}, Max = {stats.Max}, Sum = {stats.Sum}");
Console.WriteLine($"marks = {string.Join(",", marks)}, p = {p}, q = {q}");
return N % 5 + 1; // код завершення (лекція 13)

static void Swap(ref int x, ref int y) => (x, y) = (y, x);

static (int Min, int Max, int Sum) Stats(params int[] values)
{
    int min = values[0], max = values[0], sum = 0;
    foreach (int v in values)
    {
        min = Math.Min(min, v);
        max = Math.Max(max, v);
        sum += v;
    }
    return (min, max, sum);
}

static void Zero(params int[] items)
{
    for (int i = 0; i < items.Length; i++)
        items[i] = 0;
}
