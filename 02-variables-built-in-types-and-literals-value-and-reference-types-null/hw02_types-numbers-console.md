# Домашнє завдання 2. Змінні, типи, числа, null і консоль

Охоплює лекції [04. Змінні, вбудовані типи і літерали](https://kostyl.dev/csharp/fundamentals/variables-types-literals), [05. Значущі та посилальні типи, null](https://kostyl.dev/csharp/fundamentals/value-and-reference-types), [06. Числа та перетворення типів](https://kostyl.dev/csharp/fundamentals/numbers-and-conversions) і [07. Консольне введення та виведення](https://kostyl.dev/csharp/fundamentals/console-io).

## Правила

- **Ваш номер N** — той самий номер у списку групи (`1…35`), що й у ДЗ 1. Від нього залежать числа в завданнях.
- **Рівні.** Виконайте або рівні 1 і 2 разом, або лише рівень 3 (він замінює перші два).
- **Робоча папка.** Створіть папку `hw2-<прізвище>-<N>` латиницею, наприклад `hw2-bondar-07`, і виконуйте все в ній. Шлях до папки має бути видно на скріншотах.
- **Скріншоти.** На кожному видно команду запуску й результат. Назви файлів: `1-1-run.png`, `1-2-overflow.png`, `2-1-receipt.png` (або `3-1-run.png`, `3-2-boom.png`).
- **Письмові відповіді** — 2–4 речення своїми словами з посиланням на ваші числа.
- **Здача** — репозиторій GitHub або архів `.zip`: `README.md` (відповіді + посилання на скріншоти), файли `.cs`, папка `screenshots/`.

---

## Рівень 1. Значення, рядки, `null` і переповнення

1. Створіть у папці `level1/` [file-based програму](https://kostyl.dev/csharp/fundamentals/first-program-and-tooling#file-based-програми-dotnet-run-appcs) `types_check.cs` і впишіть свій номер `N`:

```csharp
const int N = 0; // ваш номер у списку

// Значення та незмінність string (лекція 05)
int a = 50 + N;
int b = a;
b += 10;

string s1 = $"ST-{N:D2}";
string s2 = s1;
s2 = s2.ToLower();

// Null-безпека (лекція 05)
string? rawInput = N % 2 == 0 ? null : $"  student_{N}  ";
string login = rawInput?.Trim() ?? "guest";

// Переповнення byte (лекції 04, 06)
byte limit = (byte)(245 + N % 11);
byte next = unchecked((byte)(limit + 15));

Console.WriteLine($"{nameof(a)}={a}, {nameof(b)}={b}");
Console.WriteLine($"{nameof(s1)}={s1}, {nameof(s2)}={s2}");
Console.WriteLine($"{nameof(login)}={login}");
Console.WriteLine($"{nameof(limit)}={limit}, {nameof(next)}={next}");
```

2. Запустіть `dotnet run types_check.cs` і зробіть скріншот виводу.
3. Додайте в кінець файлу рядок `Console.WriteLine(checked((byte)(limit + 15)));`, запустіть знову і зробіть скріншот винятку `OverflowException`.

**Відповіді:**

1. Чому після `s2 = s2.ToLower()` змінна `s1` не змінилася, а `login` для вашого `N` отримав саме таке значення?
2. Чому `unchecked((byte)(limit + 15))` дав саме ваше число `next`, і чому без `(byte)` вираз `checked(limit + 15)` не кинув би виняток ([арифметика коротких типів](https://kostyl.dev/csharp/fundamentals/variables-types-literals#арифметика-коротких-типів-в-il))?

---

## Рівень 2. Безпечне введення, округлення і чек

1. Створіть у папці `level2/` файл `receipt.cs` із константою `const int N = 0;` (ваш номер) і культурою `uk-UA` ([лекція 07](https://kostyl.dev/csharp/fundamentals/console-io#вирівнювання-і-таблиці)):
   - циклом `while` з `decimal.TryParse` запитайте ціну товару (`> 0`); повідомлення про помилку виводьте в `Console.Error` ([stderr](https://kostyl.dev/csharp/fundamentals/console-io#потоки-виводу-stdout-і-stderr));
   - обчисліть знижку `decimal discount = 0.05m + (N % 5) * 0.01m;` і ціну зі знижкою `decimal finalPrice = price * (1m - discount);`;
   - округліть `finalPrice` до 2 знаків двома способами: `Math.Round(finalPrice, 2)` і `Math.Round(finalPrice, 2, MidpointRounding.AwayFromZero)` ([лекція 06](https://kostyl.dev/csharp/fundamentals/numbers-and-conversions#округлення));
   - задайте дату `DateOnly date = new DateOnly(2026, 9, 1).AddDays(N);` і виведіть компактний чек шириною 38 символів (`new string('-', 38)`): дата (`dd.MM.yyyy`), початкова ціна, знижка (`P0`), обидва варіанти округлення (`C`), вирівняні по правому краю.
2. Запустіть `dotnet run receipt.cs`: спершу введіть `abc`, потім `-10`, а далі `100,5` (з комою). Зробіть скріншот усієї сесії.

**Відповіді:**

1. Чому для грошей у чеку використано `decimal`, а не `double`, і які значення дали `ToEven` та `AwayFromZero` для вашого `N`?
2. Що сталося б із введенням `100,5`, якби прибрати `CultureInfo.GetCultureInfo("uk-UA")` і запустити програму на системі з англійською (`en-US`) культурою ([регіональні налаштування](https://kostyl.dev/csharp/fundamentals/numbers-and-conversions#регіональні-налаштування-і-розбір-чисел))?

---

## Рівень 3. Міні-конвертер замовлення

Замінює рівні 1 і 2. Створіть у папці `level3/` файл `order_calc.cs` (~30 рядків) із `const int N = 0;`:

1. **Безпечний розбір і `null`:**
   - прочитайте назву товару через `Console.ReadLine()?.Trim()`; якщо рядок порожній (`string.IsNullOrEmpty`) або `null`, підставте `"Товар #" + N` за допомогою `??=` ([лекція 05](https://kostyl.dev/csharp/fundamentals/value-and-reference-types#null));
   - циклом `while` з `decimal.TryParse(..., NumberStyles.Number, CultureInfo.InvariantCulture, out ...)` прочитайте ціну в доларах (`> 0`, десятковий роздільник — крапка, наприклад `12.345`), а з `byte.TryParse` — кількість `qty` (`1…50`); помилки друкуйте в `Console.Error`.
2. **Обчислення і виведення:**
   - перемкніть вивід на `uk-UA` і порахуйте суму в гривнях за курсом `41.50m + (N % 10) * 0.15m`, порівнявши `Math.Round(..., 2)` і `MidpointRounding.AwayFromZero`;
   - обчисліть час готовності `new TimeOnly(9, 0).Add(TimeSpan.FromMinutes(25 + N * 3))` ([дати і час](https://kostyl.dev/csharp/fundamentals/console-io#дата-і-час-dateonly-timeonly-timespan));
   - виведіть квитанцію шириною 42 символи з шапкою в raw-рядку `"""..."""` ([лекція 04](https://kostyl.dev/csharp/fundamentals/variables-types-literals#рядкові-літерали)) і форматами `C`, `N2`, `HH:mm`;
   - якщо передано аргумент `boom` (`args.Length > 0 && args[0] == "boom"`), виконайте `Console.WriteLine(checked((byte)(qty + 230)));`.
3. Запустіть `dotnet run order_calc.cs` (введіть порожню назву, потім невірну ціну `abc`, далі `12.345` і кількість `27`), а потім `dotnet run order_calc.cs boom`. Зробіть обидва скріншоти.

**Відповіді:**

1. Навіщо в одній програмі використано `InvariantCulture` для розбору ціни і `uk-UA` для квитанції, і що б сталося з `"12.345"` у `uk-UA`?
2. Чому після `??=` компілятор не видає попередження при зверненні до `.Length` назви товару, і чому при `qty = 27` рядок `checked((byte)(qty + 230))` кинув `OverflowException`?
