# Домашнє завдання 4. Аргументи, методи, ref/out, кортежі і params

Охоплює лекції [13. Top-level statements і командний рядок](https://kostyl.dev/csharp/fundamentals/top-level-and-command-line), [14. Методи](https://kostyl.dev/csharp/fundamentals/methods) і [15. ref, out, in, кортежі та params](https://kostyl.dev/csharp/fundamentals/ref-out-tuples-params).

## Правила

- **Ваш номер N** — той самий номер у списку групи (`1…35`), що й у ДЗ 1–3. Від нього залежать числа в завданнях.
- **Рівні.** Виконайте або рівні 1 і 2 разом, або лише рівень 3 (він замінює перші два).
- **Робоча папка.** Створіть папку `hw4-<прізвище>-<N>` латиницею, наприклад `hw4-bondar-07`, і виконуйте все в ній. Шлях до папки має бути видно на скріншотах.
- **Скріншоти.** На кожному видно команду запуску і результат. Де в завданні є `echo "exit=$?"`, видно і код завершення, як на зразках. Назви файлів: `1-1-run.png`, `1-2-ref.png`, `2-1-mixed.png` (або `3-1-run.png`, `3-2-usage.png`, `3-3-out.png`).
- **Письмові відповіді** — 2–4 речення своїми словами з посиланням на ваші числа.
- **Здача** — репозиторій GitHub або архів `.zip`: `README.md` (відповіді + посилання на скріншоти), файли `.cs`, папка `screenshots/`.
- **Зразки скріншотів.** Нижче для кожного кроку є зразок вигляду для вигаданого `N = 0` (його немає в списку групи). Ваші числа відрізняються, бо залежать від вашого `N` і ваших даних. Зразок показує лише, що саме має бути видно на вашому скріншоті.
- **Оболонка.** Команди з `echo "exit=$?"` і `NAME=значення команда` — для bash/zsh. У PowerShell код завершення — `$LASTEXITCODE`, а змінну задають окремим рядком `$env:NAME = "значення"`.

---

## Рівень 1. Аргументи, ref, out, кортеж, params

1. Створіть у папці `level1/` [file-based програму](https://kostyl.dev/csharp/fundamentals/first-program-and-tooling#file-based-програми-dotnet-run-appcs) `args_check.cs` і впишіть свій номер `N`:

```csharp
const int N = 0; // ваш номер у списку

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
```

2. Запустіть програму з двома аргументами: першим — числом `40 + N` з літерою `x` в кінці (для `N = 0` це `40x`), другим — `"два слова"` у лапках. Команда: `dotnet run args_check.cs -- <перший> "два слова"; echo "exit=$?"`. Зробіть скріншот.

![Зразок для N = 0: вивід args_check.cs і код завершення](hw_screens/hw4/1-1-run.png)

3. Запустіть ще раз, тепер із першим аргументом `40 + N` без літери, і запишіть, що змінилося в рядку `TryParse`.
4. У рядку `Swap(ref a, ref b);` приберіть обидва слова `ref` (залишіть `Swap(a, b);`), запустіть `dotnet run args_check.cs` і зробіть скріншот помилок компіляції. Поверніть `ref` назад.

![Зразок для N = 0: помилки CS1620 після видалення ref](hw_screens/hw4/1-2-ref.png)

**Відповіді:**

1. Які значення мали `a` і `b` до і після `Swap` для вашого `N`? Чому масив `marks` після `Zero(marks)` обнулився, а `p` і `q` після `Zero(p, q)` не змінилися ([params і готовий масив](https://kostyl.dev/csharp/fundamentals/ref-out-tuples-params#params-змінна-кількість-аргументів))?
2. Який код завершення ви отримали, яким рядком програми він задається і чому в оболонці його видно лише після завершення команди ([код виходу](https://kostyl.dev/csharp/fundamentals/top-level-and-command-line#код-виходу))? Чому `TryParse` для вашого першого аргументу з літерою повернув `False`, а `parsed` дорівнює `0`, а не виняток ([правила out](https://kostyl.dev/csharp/fundamentals/ref-out-tuples-params#правила-out))?
3. Що означає помилка `CS1620` і чому слово `ref` вимагається саме в місці виклику, а не лише в оголошенні методу ([правила ref](https://kostyl.dev/csharp/fundamentals/ref-out-tuples-params#правила-ref))?

---

## Рівень 2. Статистика чисел з командного рядка

1. Створіть у папці `level2/` файл `numstat.cs` із константою `const int N = 0;` (ваш номер) і культурою `uk-UA` ([вирівнювання і таблиці](https://kostyl.dev/csharp/fundamentals/console-io#вирівнювання-і-таблиці)). Програма:
   - читає з `args` цілі числа та необов'язковий прапорець `--min=K` (в будь-якому місці). Число розбирає власний метод `static bool TryParseInt(string text, out int value)` через `int.TryParse` з `CultureInfo.InvariantCulture`. Усе, що не число і не коректний `--min=`, друкує в `Console.Error` як `пропущено: «аргумент»` і рахує як пропущене ([CLI-утиліта з прапорцями](https://kostyl.dev/csharp/fundamentals/top-level-and-command-line#cli-утиліта-з-прапорцями));
   - поріг за замовчуванням — `N % 5`. Назва в першому рядку звіту береться зі змінної оточення `NUMSTAT_TITLE`, а якщо її немає, це слово `Статистика` ([змінні оточення](https://kostyl.dev/csharp/fundamentals/top-level-and-command-line#змінні-оточення));
   - зберігає прочитані числа в масиві `int[] values = new int[args.Length]`, наприкінці зменшує його до фактичної кількості через `Array.Resize(ref values, count)` ([ref і масив](https://kostyl.dev/csharp/fundamentals/ref-out-tuples-params#усі-форми-ref));
   - `static int[] Filter(int[] items, int min)` повертає лише числа, не менші за поріг; `static (int Count, int Min, int Max, double Average) Analyze(int[] items)` повертає кортеж ([кортеж як результат методу](https://kostyl.dev/csharp/fundamentals/ref-out-tuples-params#кортеж-як-результат-методу));
   - друкує перший рядок `Назва: поріг K, прочитано X, відібрано Y`, потім мінімум і максимум (назва вирівняна вліво на 10 символів, число вправо на 8) і середнє з двома знаками (`F2`);
   - код завершення: `0` — усе гаразд, `1` — були пропущені аргументи, `2` — після фільтра не лишилося чисел (тоді повідомлення `немає чисел для обробки` у `Console.Error`) ([три способи завершити програму](https://kostyl.dev/csharp/fundamentals/top-level-and-command-line#три-способи-завершити-програму)).
2. Запустіть `dotnet run numstat.cs -- 5 <12 + N> x -3 --min=<N % 5> 9 7 1.5; echo "exit=$?"` і зробіть скріншот.

![Зразок для N = 0: два пропущені аргументи, код завершення 1](hw_screens/hw4/2-1-mixed.png)

3. Запустіть із змінною оточення: `NUMSTAT_TITLE='Сесія <N>' dotnet run numstat.cs -- 20 15 40; echo "exit=$?"` і зробіть скріншот.

![Зразок для N = 0: назва зі змінної оточення, код завершення 0](hw_screens/hw4/2-2-env.png)

4. Запустіть `ls; dotnet run numstat.cs -- 3 * 4; echo "exit=$?"` (зірочка без лапок) і зробіть скріншот. Потім повторіть команду з `2>/dev/null` наприкінці команди (перед `;`) й запишіть, що зникло з виводу.

![Зразок для N = 0: оболонка підставила імена файлів замість зірочки](hw_screens/hw4/2-3-glob.png)

**Відповіді:**

1. Які аргументи в кроці 2 пропущено і чому саме вони, а не `-3`? Який код завершення ви отримали і чому не `2`? Що саме зникло з виводу після `2>/dev/null` і що це доводить про `Console.Error` ([stdout і stderr](https://kostyl.dev/csharp/fundamentals/top-level-and-command-line#код-виходу))?
2. Що програма отримала замість `*` у кроці 4 і хто це зробив: оболонка чи `dotnet`? Як записати команду, щоб `*` потрапила в `args` як символ ([лапки, пробіли і зірочка](https://kostyl.dev/csharp/fundamentals/top-level-and-command-line#лапки-пробіли-і-зірочка))?

---

## Рівень 3. Звіт за аргументами з рекурсією

Замінює рівні 1 і 2. Створіть у папці `level3/` файл `report.cs` (~80 рядків) із `const int N = 0;` і культурою `uk-UA`:

1. **Аргументи.**
   - Якщо аргументів немає, надрукуйте в `Console.Error` рядок `використання: dotnet run report.cs -- [--pass=K] Прізвище=оцінки ...` і завершіть програму з кодом `2`.
   - Поріг `pass = 5 + N % 4`. Якщо перший аргумент має вигляд `--pass=K` і `K` — ціле число, поріг стає `K`, а читання записів починається з наступного аргументу.
   - Заголовок бере зі змінної оточення `REPORT_TITLE` (за замовчуванням `Звіт`) і друкує `Заголовок, поріг K`.
2. **Записи.** Кожен аргумент має вигляд `Прізвище=10,12,11`. Метод `static bool TryParseEntry(string text, out string name, out int[] marks)` розбирає його через `Split('=', 2)` і `Split(',')`. На будь-якій помилці (немає `=`, порожнє прізвище, оцінка не число) він повертає `false`. Тоді викликач друкує в `Console.Error` текст `пропущено: «аргумент»`, рахує пропущений запис і переходить до наступного через `continue` ([break і continue](https://kostyl.dev/csharp/fundamentals/loops#break-і-continue)).
3. **Рядки звіту.** Метод `static (double Average, int Best, int Count) Summarize(int[] marks)` повертає кортеж. Метод-вираз `static string Level(double average, int pass)` повертає «високий» при `>= 10.5`, «достатній» при `>= pass`, інакше «потрібна допомога» ([метод-вираз](https://kostyl.dev/csharp/fundamentals/methods#метод-вираз)). Рядок: прізвище (вліво на 10), кількість (3), середня (`F2`, 8), найкраща (5) і рівень.
4. **Рекурсія з лічильником.** `static long Fib(int n, ref int calls)` збільшує `calls` на початку кожного виклику і рахує числа Фібоначчі наївною рекурсією (`n < 2 ? n : Fib(n - 1, ref calls) + Fib(n - 2, ref calls)`) ([рекурсія](https://kostyl.dev/csharp/fundamentals/methods#рекурсія-і-stack-overflow)). Викличте для `18 + N % 8` і надрукуйте `Fib(n) = значення, викликів: кількість` з роздільниками розрядів (`N0`).
5. **Підсумок.** Метод `static int Total(params int[] parts)` складає кількість виведених і пропущених записів. Надрукуйте `рядків: X, пропущено: Y, разом: Z`. Код завершення — `1`, якщо були пропущені записи, інакше `0`.
6. Запустіть `dotnet run report.cs -- --pass=<6 + N % 4> Прізвище=оцінки ...; echo "exit=$?"` з трьома коректними записами зі своїми даними, одним записом `Шевчук=8,x` і одним словом без `=`. Зробіть скріншот.

![Зразок для N = 0: звіт, два пропущені записи і підрахунок викликів Fib](hw_screens/hw4/3-1-run.png)

7. Запустіть без аргументів: `dotnet run report.cs; echo "exit=$?"` і зробіть скріншот.

![Зразок для N = 0: використання і код завершення 2](hw_screens/hw4/3-2-usage.png)

8. **Навмисна помилка.** У методі `TryParseEntry` видаліть два перші рядки тіла (`name = "";` і `marks = [];`), запустіть `dotnet run report.cs -- Коваль=10` і зробіть скріншот помилок. Поверніть рядки назад.

![Зразок для N = 0: помилки CS0177 в TryParseEntry](hw_screens/hw4/3-3-out.png)

**Відповіді:**

1. Скільки викликів `Fib` зробила програма для вашого `n`? Змініть `18 + N % 8` на `17 + N % 8`, запустіть ще раз і запишіть нову кількість. У скільки разів вона зменшилась і яке число це нагадує? Чому лічильник передано через `ref`, а не повернуто з методу ([ref: параметр як псевдонім](https://kostyl.dev/csharp/fundamentals/ref-out-tuples-params#ref-параметр-як-псевдонім), [рекурсія](https://kostyl.dev/csharp/fundamentals/methods#рекурсія-і-stack-overflow))?
2. Які записи пропущено у вашому запуску і яким кодом завершилась програма? Яку помилку дав компілятор у кроці 8, у яких рядках і чому `out`-параметри мають бути присвоєні навіть на гілці `return false`, якщо викликач їх потім не читає ([правила out](https://kostyl.dev/csharp/fundamentals/ref-out-tuples-params#правила-out))?
