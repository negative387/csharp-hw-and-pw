using System.Globalization;

const int N = 7;

Console.Write("Введіть назву товару: ");
string? product = Console.ReadLine()?.Trim();

if (string.IsNullOrEmpty(product)) 
{
    product = null;
}
product ??= "Товар #" + N;

Console.Write("Введіть ціну в доларах: ");
string? inputPrice = Console.ReadLine()?.Trim();
decimal price;

while (!decimal.TryParse(inputPrice, NumberStyles.Number, CultureInfo.InvariantCulture, out price) || price <= 0) 
{
    Console.Error.WriteLine("ПОМИЛКА ЗАПИСУ ЦІНИ! (написано ціну не з крапкою або ціна меньше 0)");
    Console.Write("Введіть ціну в доларах знову : ");
    inputPrice = Console.ReadLine()?.Trim();
}

Console.Write("Введіть кількість товару (від 1 до 50): ");
string? inputQuantity = Console.ReadLine()?.Trim();
byte quantity;

while (!byte.TryParse(inputQuantity, out quantity) || quantity < 1 || quantity > 50)
{
    Console.Error.WriteLine("ПОМИЛКА ЗАПИСУ КІЛЬКОСТІ! (кількість має бути цілим числом від 1 до 50)");
    Console.Write("Введіть кількість товару (від 1 до 50) знову: ");
    inputQuantity = Console.ReadLine()?.Trim();
}

var culture = new CultureInfo("uk-UA");
CultureInfo.CurrentCulture = culture;

decimal rate = (41.50m + (N % 10) * 0.15m);
decimal rawTotalGrivnya = price * quantity * rate;
decimal roundToEven = Math.Round(rawTotalGrivnya, 2);
decimal roundAwayFromZero = Math.Round(rawTotalGrivnya, 2, MidpointRounding.AwayFromZero);

TimeOnly readyTime = new TimeOnly(9, 0).Add(TimeSpan.FromMinutes(25 + N * 3));

string line = new string('=', 42);
string dash = new string('-', 42);

string header = """
    ==========================================
                      ЧЕК:
    ==========================================
    """;

Console.WriteLine($"\n{header}");
Console.WriteLine($"Товар #{N,-20} Готово о {readyTime:HH:mm}");
Console.WriteLine(dash);
Console.WriteLine($"Товар: \"{product}\"");
Console.WriteLine($"Ціна: {price:N2}$");
Console.WriteLine($"Кількість:  {quantity} шт.");
Console.WriteLine($"Курс: {rate}");
Console.WriteLine($"Точна сума: {rawTotalGrivnya:N4} грн");
Console.WriteLine(dash);
Console.WriteLine($"До сплати (AwayFromZero): {roundAwayFromZero,15:C}");
Console.WriteLine($"До сплати (ToEven):       {roundToEven,15:C}");
Console.WriteLine(line);

if (args.Length > 0 && args[0] == "boom")
{
    Console.WriteLine(checked((byte)(quantity + 230)));
}