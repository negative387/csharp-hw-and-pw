# Домашнє завдання 5. NuGet, винятки і колекції

Охоплює лекції [16. NuGet і пакети](https://kostyl.dev/csharp/fundamentals/nuget-packages), [17. Основи винятків](https://kostyl.dev/csharp/fundamentals/exceptions-basics) і [18. Основи колекцій](https://kostyl.dev/csharp/fundamentals/collections-basics), із коротким повторенням `ref`, `out` і кортежів з [15. ref, out, in, кортежі та params](https://kostyl.dev/csharp/fundamentals/ref-out-tuples-params).

## Правила

- **Ваш номер N** — той самий номер у списку групи (`1…35`), що й у ДЗ 1–4. Від нього залежать числа в завданнях.
- **Рівні.** Виконайте або рівні 1 і 2 разом, або лише рівень 3 (він замінює перші два).
- **Робоча папка.** Створіть папку `hw5-<прізвище>-<N>` латиницею, наприклад `hw5-bondar-07`, і виконуйте все в ній. Шлях до папки має бути видно на скріншотах.
- **Скріншоти.** На кожному видно команду запуску і результат. Де в завданні є `echo "exit=$?"`, видно і код завершення, як на зразках. Назви файлів: `1-1-run.png`, `1-2-foreach.png`, `2-1-packages.png`, `2-2-run.png`, `2-3-vuln.png` (або `3-1-packages.png`, `3-2-run.png`, `3-3-rethrow.png`).
- **Письмові відповіді** — 2–4 речення своїми словами з посиланням на ваші числа.
- **Здача** — репозиторій GitHub або архів `.zip`: `README.md` (відповіді + посилання на скріншоти), файли `.cs` і `.csproj` (без папок `bin/` і `obj/`), папка `screenshots/`.
- **Зразки скріншотів.** Нижче для кожного кроку є зразок вигляду для вигаданого `N = 0` (його немає в списку групи). Ваші числа відрізняються, бо залежать від вашого `N` і ваших даних. Зразок показує лише, що саме має бути видно на вашому скріншоті.
- **Оболонка.** Команди з `echo "exit=$?"` — для bash/zsh. У PowerShell код завершення — `$LASTEXITCODE`.

---

## Рівень 1. Директива `#:package`, колекції, винятки і повторення `ref`/`out`/кортежів

1. Створіть у папці `level1/` [file-based програму](https://kostyl.dev/csharp/fundamentals/first-program-and-tooling#file-based-програми-dotnet-run-appcs) `col_check.cs` і впишіть свій номер `N`:

```csharp
#:package Humanizer.Core@3.0.10
#:package Humanizer.Core.uk@3.0.10

using System.Globalization;
using Humanizer;

const int N = 0; // ваш номер у списку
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
```

2. Запустіть `dotnet run col_check.cs; echo "exit=$?"` і зробіть скріншот `1-1-run.png`.

![Зразок для N = 0: вивід col_check.cs](hw_screens/hw5/1-1-run.png)

3. **Навмисна помилка.** Після рядка `RunDivide(100, 0);` додайте `foreach (int x in list) if (x % 2 == 0) list.Remove(x);`, запустіть `dotnet run col_check.cs; echo "exit=$?"` і зробіть скріншот `1-2-foreach.png`. Після цього приберіть доданий рядок.

![Зразок для N = 0: InvalidOperationException під час зміни List у foreach](hw_screens/hw5/1-2-foreach.png)

**Відповіді:**

1. Які значення `Count`, `Capacity` і кількість розширень ви отримали для вашого `N`? Які кроки проходила `Capacity` і чому після циклу вона більша за `Count` ([Count і Capacity](https://kostyl.dev/csharp/fundamentals/collections-basics#count-і-capacity))?
2. Чому `TryGetValue("КАВА", out int coffeePrice)` знайшов запис `"кава"`, а для `"матча"` повернув `False` і `0`, не кинувши `KeyNotFoundException` ([порівняння ключів](https://kostyl.dev/csharp/fundamentals/collections-basics#порівняння-ключів), [Dictionary](https://kostyl.dev/csharp/fundamentals/collections-basics#dictionary-словник))? Навіщо в `col_check.cs` підключено два пакети `Humanizer.Core` і `Humanizer.Core.uk` ([файл з директивою #:package](https://kostyl.dev/csharp/fundamentals/nuget-packages#файл-з-директивою-package))?
3. Чому `[finally]` надрукувалося в обох викликах `RunDivide` — і при успішному діленні, і при винятку ([finally](https://kostyl.dev/csharp/fundamentals/exceptions-basics#finally))? Який виняток і код завершення ви отримали в кроці 3 та як правильно видаляти елементи зі списку ([зміна списку під час foreach](https://kostyl.dev/csharp/fundamentals/collections-basics#зміна-списку-під-час-foreach))?

---

## Рівень 2. Проєкт `.csproj`: облік витрат із NuGet, колекціями та аудитом вразливостей

1. Створіть консольний проєкт у папці `level2/expense-app/` і додайте **лише один** пакет `Humanizer.Core.uk`:

```bash
dotnet new console -o level2/expense-app
cd level2/expense-app
dotnet package add Humanizer.Core.uk --version 3.0.10
```

2. Перевірте прямі й транзитивні залежності командами `dotnet package list --include-transitive` і `dotnet nuget why . Humanizer.Core` ([транзитивні залежності](https://kostyl.dev/csharp/fundamentals/nuget-packages#транзитивні-залежності)). Зробіть скріншот `2-1-packages.png`.

![Зразок для N = 0: транзитивна залежність Humanizer.Core у проєкті expense-app](hw_screens/hw5/2-1-packages.png)

3. Замініть `Program.cs` програмою (~65 рядків) із константою `const int N = 0;` і культурою `uk-UA`:
   - якщо аргументів немає, друкує в `Console.Error` рядок `використання: dotnet run -- Категорія=сума ...` і завершується з кодом `2`;
   - метод `static (string Category, int Amount) ParseExpense(string raw)` перевіряє рядок через `ArgumentException.ThrowIfNullOrWhiteSpace(raw)`, розбиває по `'='` (`Split('=', 2)`), кидає `FormatException` при відсутності `'='` або порожній категорії, розбирає суму через `int.Parse(..., CultureInfo.InvariantCulture)` і перевіряє її через `ArgumentOutOfRangeException.ThrowIfNegativeOrZero(amount)` ([перевірка аргументів методу](https://kostyl.dev/csharp/fundamentals/exceptions-basics#перевірка-аргументів-методу));
   - головний цикл групує суми у `Dictionary<string, List<int>>` із `StringComparer.OrdinalIgnoreCase` ([словник як лічильник і групувальник](https://kostyl.dev/csharp/fundamentals/collections-basics#словник-як-лічильник-і-групувальник)). Виклик `ParseExpense` обгорнутий у `try` із двома окремими `catch`:
     - `catch (ArgumentOutOfRangeException ex)` — друкує `відхилено (діапазон): «raw» ({ex.ParamName})` у `Console.Error`;
     - `catch (FormatException)` — друкує `відхилено (формат): «raw»` у `Console.Error`;
     - `finally` — збільшує лічильник `processed`;
   - сортує ключі у `List<string>` (`Sort(StringComparer.OrdinalIgnoreCase)`) і для кожної категорії виводить: назву (вліво на 12), кількість записів (2), суму (вправо на 6) і суму словами через `sum.ToWords(uk)` з пакета `Humanizer`;
   - усі категорії, де сума `>= 100 + N * 5`, додає у `HashSet<string>` (`StringComparer.OrdinalIgnoreCase`) і друкує рядок `Великі (>= поріг): ...`, потім `Разом: X грн (словами)` і `Оброблено: X, прийнято: Y, відхилено: Z`;
   - код завершення: `1`, якщо є відхилені аргументи, інакше `0`.
4. Запустіть `dotnet run -- кава=85 Транспорт=<120 + N> Кава=95 обід=-10 їжа=abc помилка; echo "exit=$?"` і зробіть скріншот `2-2-run.png`.

![Зразок для N = 0: групування витрат, перехоплення винятків і Humanizer](hw_screens/hw5/2-2-run.png)

5. **Аудит вразливостей.** Додайте стару версію `Newtonsoft.Json`: `dotnet package add Newtonsoft.Json --version 12.0.3`, виконайте `dotnet package list --vulnerable`, а потім `dotnet package update --vulnerable` ([відомі вразливості](https://kostyl.dev/csharp/fundamentals/nuget-packages#відомі-вразливості)). Зробіть скріншот `2-3-vuln.png`. Після цього приберіть непотрібний пакет: `dotnet package remove Newtonsoft.Json`.

![Зразок для N = 0: виявлення вразливості NU1903 і оновлення пакетів](hw_screens/hw5/2-3-vuln.png)

**Відповіді:**

1. Чому в `expense-app.csproj` записано лише `Humanizer.Core.uk`, але `Humanizer.Core` з'явився у виводі `dotnet package list --include-transitive` і метод `ToWords` працює без окремого `PackageReference`? Який код попередження (`NU190x`) і до якої версії оновив `Newtonsoft.Json` виклик `dotnet package update --vulnerable` — і чому не до останньої версії на nuget.org ([транзитивні залежності](https://kostyl.dev/csharp/fundamentals/nuget-packages#транзитивні-залежності), [відомі вразливості](https://kostyl.dev/csharp/fundamentals/nuget-packages#відомі-вразливості))?
2. Які аргументи з кроку 4 потрапили в `catch (ArgumentOutOfRangeException)`, а які — в `catch (FormatException)`? Чому не можна поставити `catch (Exception)` перед цими двома блоками ([порядок catch](https://kostyl.dev/csharp/fundamentals/exceptions-basics#порядок-catch)) і навіщо словнику `expenses` передано `StringComparer.OrdinalIgnoreCase`?

---

## Рівень 3. Проєкт `.csproj`: аудит подій із NuGet, ланцюжком винятків і множинами

Замінює рівні 1 і 2. Створіть консольний проєкт у папці `level3/event-audit/`:

1. **NuGet і аудит.**
   - Виконайте:
     ```bash
     dotnet new console -o level3/event-audit
     cd level3/event-audit
     dotnet package add Humanizer.Core.uk --version 3.0.10
     dotnet package add Newtonsoft.Json --version 12.0.3
     ```
   - Запустіть `dotnet package list --include-transitive` і `dotnet package list --vulnerable` — зробіть скріншот `3-1-packages.png`.
   - Виконайте `dotnet package update --vulnerable` (занотуйте нову версію для відповіді), після чого видаліть непотрібний `Newtonsoft.Json`: `dotnet package remove Newtonsoft.Json`.

![Зразок для N = 0: транзитивні залежності та аудит вразливостей у event-audit](hw_screens/hw5/3-1-packages.png)

2. **Програма `Program.cs` (~95 рядків)** із `const int N = 0;` і культурою `uk-UA`:
   - **Аргументи.** Без аргументів — друкує в `Console.Error` рядок `використання: dotnet run -- [--limit=M] Користувач:тег:хвилини ...` і завершується з кодом `2`. Якщо перший аргумент починається з `--limit=`, розбирає `M` (`int.Parse` + `ArgumentOutOfRangeException.ThrowIfNegativeOrZero`); на помилці через `catch (Exception ex) when (ex is FormatException or ArgumentOutOfRangeException)` ([усі форми catch](https://kostyl.dev/csharp/fundamentals/exceptions-basics#усі-форми-catch)) друкує `некоректний ліміт: «аргумент»` і завершується з кодом `2`. За замовчуванням `limit = 60 + N * 5`.
   - **Розбір і повторне кидання.**
     - `static (string User, string Tag, int Minutes) ParseRecord(string raw)` розбиває рядок по `':'` на 3 частини; при іншій кількості частин або порожньому імені/тегу кидає `FormatException`; розбирає хвилини через `int.Parse` і перевіряє `ThrowIfNegativeOrZero` та `ThrowIfGreaterThan(minutes, 1440)`.
     - `static (string User, string Tag, int Minutes) LoadRecord(string raw)` викликає `ParseRecord(raw)` у `try`:
       - `catch (FormatException ex)` — обгортає у `throw new InvalidOperationException($"некоректний запис «{raw}»", ex);` ([стек вкладеного винятку](https://kostyl.dev/csharp/fundamentals/exceptions-basics#стек-вкладеного-винятку));
       - `catch (ArgumentOutOfRangeException)` — передає далі через `throw;` ([throw; і throw ex;](https://kostyl.dev/csharp/fundamentals/exceptions-basics#throw-і-throw-ex)).
   - **Колекції.**
     - `Dictionary<string, int>` (`StringComparer.OrdinalIgnoreCase`) — сумарні хвилини на користувача.
     - `Dictionary<string, HashSet<string>>` (`StringComparer.OrdinalIgnoreCase`) — унікальні теги кожного користувача (також без урахування регістру).
     - У `catch (ArgumentOutOfRangeException ex)` у головному циклі друкує в `Console.Error` тип, аргумент, `ParamName` і рядки з `ex.StackTrace`, що містять `ParseRecord` або `LoadRecord`. У `catch (InvalidOperationException ex)` друкує тип, `ex.InnerException?.GetType().Name` і повідомлення. У `finally` рахує `processed`.
   - **Звіт і множини.**
     - Заголовок: `Аудит подій (ліміт: <TimeSpan.FromMinutes(limit).Humanize(2, uk)>)`.
     - Відсортовані користувачі: ім'я (вліво на 10), хвилини (вправо на 4), тривалість через `Humanize(2, uk)` (вліво на 20) і відсортовані унікальні теги в `[...]`.
     - Множина `overLimit` (`mins >= limit`) і множина `withinLimit`, отримана з копії `allUsers` через `withinLimit.ExceptWith(overLimit)` ([операції над множинами](https://kostyl.dev/csharp/fundamentals/collections-basics#операції-над-множинами)).
     - Підсумок `Усього записів: X, прийнято: Y, помилок: Z`; код завершення `1`, якщо є помилки, інакше `0`.
3. Запустіть `dotnet run -- --limit=<60 + N * 5> Олена:код:45 Тарас:тести:30 олена:код:35 Олена:ревю:20 Тарас:код:-5 ПоганийЗапис; echo "exit=$?"` і зробіть скріншот `3-2-run.png`.

![Зразок для N = 0: звіт event-audit, InnerException і збережений стек ParseRecord](hw_screens/hw5/3-2-run.png)

4. **Навмисна помилка (`throw ex;`).** У методі `LoadRecord` замініть `catch (ArgumentOutOfRangeException) { throw; }` на `catch (ArgumentOutOfRangeException ex) { throw ex; }`, запустіть `dotnet run -- Тарас:код:-5; echo "exit=$?"` і зробіть скріншот `3-3-rethrow.png`. Поверніть `throw;` назад.

![Зразок для N = 0: попередження CA2200 і втрата кадру ParseRecord при throw ex;](hw_screens/hw5/3-3-rethrow.png)

**Відповіді:**

1. Чому в `dotnet package list --include-transitive` з'явився `Humanizer.Core`, хоча ви додавали лише `Humanizer.Core.uk`? Який рівень небезпеки (`Severity`) показав `dotnet package list --vulnerable` для `Newtonsoft.Json 12.0.3` і до якої версії його оновив `dotnet package update --vulnerable` ([транзитивні залежності](https://kostyl.dev/csharp/fundamentals/nuget-packages#транзитивні-залежності), [відомі вразливості](https://kostyl.dev/csharp/fundamentals/nuget-packages#відомі-вразливості))?
2. Що змінилося в попередженні компілятора (`CA2200`) і в рядках `StackTrace` після заміни `throw;` на `throw ex;` у кроці 4? Навіщо для `FormatException` використано обгортання з `InnerException` ([throw; і throw ex;](https://kostyl.dev/csharp/fundamentals/exceptions-basics#throw-і-throw-ex), [стек вкладеного винятку](https://kostyl.dev/csharp/fundamentals/exceptions-basics#стек-вкладеного-винятку)) і чому для `withinLimit` робиться копія `allUsers` перед `ExceptWith` ([операції над множинами](https://kostyl.dev/csharp/fundamentals/collections-basics#операції-над-множинами))?
