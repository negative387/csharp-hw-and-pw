const int N = 1; // ваш номер у списку
int pin = 1000 + N * 137 % 9000;

Console.Write("PIN: ");
string? input = Console.ReadLine();
if (int.TryParse(input, out int entered) && IsCorrect(entered, pin))
{
    Console.WriteLine("Сейф відкрито");
}
else
{
    Console.WriteLine("Неправильний PIN");
}

static bool IsCorrect(int entered, int expected) => entered == expected;
