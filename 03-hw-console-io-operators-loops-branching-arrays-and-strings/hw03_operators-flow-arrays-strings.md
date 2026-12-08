# Домашнє завдання 3. Оператори, розгалуження, цикли, масиви і рядки

Охоплює лекції [08. Оператори та вирази](https://kostyl.dev/csharp/fundamentals/operators), [09. Розгалуження: if, ?:, switch, шаблони](https://kostyl.dev/csharp/fundamentals/branching-and-switch), [10. Цикли](https://kostyl.dev/csharp/fundamentals/loops), [11. Масиви](https://kostyl.dev/csharp/fundamentals/arrays) і [12. Рядки](https://kostyl.dev/csharp/fundamentals/strings).

## Правила

- **Ваш номер N** — той самий номер у списку групи (`1…35`), що й у ДЗ 1 і ДЗ 2. Від нього залежать числа в завданнях.
- **Рівні.** Виконайте або рівні 1 і 2 разом, або лише рівень 3 (він замінює перші два).
- **Робоча папка.** Створіть папку `hw3-<прізвище>-<N>` латиницею, наприклад `hw3-bondar-07`, і виконуйте все в ній. Шлях до папки має бути видно на скріншотах.
- **Скріншоти.** На кожному видно команду запуску й результат. Назви файлів: `1-1-run.png`, `1-2-index.png`, `2-1-session.png` (або `3-1-run.png`, `3-2-boom.png`).
- **Письмові відповіді** — 2–4 речення своїми словами з посиланням на ваші числа.
- **Здача** — репозиторій GitHub або архів `.zip`: `README.md` (відповіді + посилання на скріншоти), файли `.cs`, папка `screenshots/`.
- **Зразки скріншотів.** Нижче для кожного кроку є зразок вигляду для вигаданого `N = 0` (його немає в списку групи). Ваші числа відрізняються, бо залежать від вашого `N` і ваших даних. Зразок показує лише, що саме має бути видно на вашому скріншоті.

---

## Рівень 1. Порядок обчислення, копії масивів, рядки

1. Створіть у папці `level1/` [file-based програму](https://kostyl.dev/csharp/fundamentals/first-program-and-tooling#file-based-програми-dotnet-run-appcs) `flow_check.cs` і впишіть свій номер `N`:

```csharp
const int N = 0; // ваш номер у списку

// Оператори і скорочене обчислення (лекція 08)
int x = 10 + N;
int y = x++ + ++x;
int flags = (N << 3) | 0b101;
bool ok = Probe("A", N % 2 == 0) && Probe("B", true) || Probe("C", true);

// switch expression з діапазонами (лекція 09)
string zone = (N % 12) switch
{
    < 3 => "A",
    < 6 => "B",
    < 9 => "C",
    _ => "D",
};

// масиви: посилання і копія (лекція 11)
int[] data = new int[6];
for (int i = 0; i < data.Length; i++)
{
    data[i] = (N + i * 7) % 10;
}
int[] alias = data;
int[] copy = (int[])data.Clone();
alias[0] = 99;

// рядки (лекція 12)
string code = $"ORD-{N:D2}-{N * 7 % 100:D2}";
string[] parts = code.Split('-');
string lower = code.ToLower();

Console.WriteLine($"x={x}, y={y}");
Console.WriteLine($"flags={Convert.ToString(flags, 2)}, ok={ok}, zone={zone}");
Console.WriteLine($"data={string.Join(",", data)}");
Console.WriteLine($"copy={string.Join(",", copy)}");
Console.WriteLine($"{ReferenceEquals(data, alias)} {ReferenceEquals(data, copy)}");
Console.WriteLine($"code={code}, parts={parts.Length}, lower={lower}, last={parts[^1]}");

static bool Probe(string name, bool value)
{
    Console.WriteLine($"Probe {name}");
    return value;
}
```

2. Запустіть `dotnet run flow_check.cs` і зробіть скріншот виводу.

![Зразок для N = 0: вивід flow_check.cs](hw_screens/hw3/1-1-run.png)

3. Додайте в кінець верхньої частини файлу (перед методом `Probe`) рядок `Console.WriteLine(data[data.Length]);`, запустіть знову і зробіть скріншот винятку `IndexOutOfRangeException`.

![Зразок для N = 0: IndexOutOfRangeException](hw_screens/hw3/1-2-index.png)

**Відповіді:**

1. Розпишіть, як отримано `y` для вашого `N`: яке значення мав `x` на кожному кроці виразу `x++ + ++x` ([інкремент і декремент](https://kostyl.dev/csharp/fundamentals/operators#інкремент-і-декремент)). Які рядки `Probe` надруковано для вашого `N` і чому не всі три ([логічні оператори](https://kostyl.dev/csharp/fundamentals/operators#логічні-оператори))?
2. Чому `copy[0]` відрізняється від `data[0]`, а `alias[0]` — ні? Скільки різних масивів існує в купі і до якого з них веде кожна змінна ([усі способи скопіювати масив](https://kostyl.dev/csharp/fundamentals/arrays#усі-способи-скопіювати-масив))?

---

## Рівень 2. Статистика оцінок

1. Створіть у папці `level2/` файл `marks_report.cs` із константою `const int N = 0;` (ваш номер) і культурою `uk-UA` ([лекція 07](https://kostyl.dev/csharp/fundamentals/console-io#вирівнювання-і-таблиці)). Програма:
   - циклом `while` читає з `Console.ReadLine()` рядок з оцінками за 12-бальною шкалою через пробіл (`Split` з `StringSplitOptions.RemoveEmptyEntries`). Якщо будь-яке слово не є цілим числом від 1 до 12 (`int.TryParse` і шаблон `is >= 1 and <= 12`), друкує помилку в `Console.Error` і просить ввести рядок знову ([цикл безпечного введення](https://kostyl.dev/csharp/fundamentals/console-io#цикл-безпечного-введення));
   - одним проходом `foreach` рахує, скільки разів трапилась кожна оцінка (масив лічильників, індекс — сама оцінка), і скільки оцінок не менші за поріг `pass = 4 + N % 5`;
   - друкує гістограму від 12 до 1 (`new string('*', n)`), пропускаючи оцінки без жодного входження;
   - створює відсортовану **копію** масиву оцінок (`Clone` і `Array.Sort`) і друкує кількість оцінок, середню з двома знаками (`F2`), максимум (`sorted[^1]`), кількість тих, що склали, і оцінки за спаданням;
   - шукає в копії оцінку `wanted = 7 + N % 6` через `Array.BinarySearch` і друкує результат.
2. Запустіть `dotnet run marks_report.cs`: спершу введіть `abc 5`, потім `13 5`, а далі дев'ять власних оцінок (від 1 до 12, серед яких принаймні три однакові). Зробіть скріншот усієї сесії.

![Зразок для N = 0: сесія з двома помилками введення і правильним рядком](hw_screens/hw3/2-1-session.png)

3. Видаліть виклик `Array.Sort`, запустіть знову з тими самими оцінками і зробіть скріншот рядка з `BinarySearch`.

![Зразок для N = 0 з оцінками прикладу: BinarySearch без сортування](hw_screens/hw3/2-2-nosort.png)

**Відповіді:**

1. Чому масив лічильників має 13 елементів і що лежить у `counts[0]`? Чому сортується копія, а не сам масив оцінок ([масив як параметр і копії](https://kostyl.dev/csharp/fundamentals/arrays#усі-способи-скопіювати-масив))?
2. Що повернув `BinarySearch` для вашого `wanted` до і після видалення `Array.Sort` і чому результати різні ([бінарний пошук](https://kostyl.dev/csharp/fundamentals/arrays#бінарний-пошук))? Чи було повідомлення про помилку?

---

## Рівень 3. Звіт з файлу оцінок

Замінює рівні 1 і 2. Створіть у папці `level3/` файл `report.cs` (~45 рядків) із `const int N = 0;` і культурою `uk-UA`:

1. **Введення.**
   - Масиви `string[] names = new string[10]` і `int[][] marks = new int[10][]`. Цикл `while (count < names.Length)` читає рядки формату `Прізвище;Ім'я;оцінки через кому`, наприклад `Коваль;Олена;10,12,11`. Порожній рядок (`string.IsNullOrWhiteSpace`) або кінець введення завершує читання через `break`.
   - Рядок розбийте через `Split(';', StringSplitOptions.TrimEntries)`, оцінки — через `Split(',')` і `int.TryParse`. Якщо полів не три або оцінка не число, надрукуйте в `Console.Error` текст `пропущено: «рядок»` і перейдіть до наступного рядка через `continue` ([break і continue](https://kostyl.dev/csharp/fundamentals/loops#break-і-continue)).
   - У `names` запишіть `"Прізвище І."` (перша літера імені з крапкою), у `marks` — масив оцінок.
2. **Звіт.**
   - Через `StringBuilder` і `AppendLine` збудуйте таблицю: прізвище з ініціалом (вирівняно вліво, 12 символів), кількість оцінок (3), середня (`F2`, 7 символів) і рівень. Середню беріть через `marks[i].Average()`.
   - Рівень визначте switch expression із шаблонами відношення: `>= 10.5 + N % 3` — «високий», `>= 7` — «достатній», решта — «потрібна допомога» ([шаблони відношення](https://kostyl.dev/csharp/fundamentals/branching-and-switch#діапазони)).
3. **Замір.** Задайте `int size = 2000 + N * 100;`. Збудуйте рядок з `size` символів `x` двома способами: `s += "x"` у циклі і `StringBuilder.Append`. Для кожного способу виміряйте виділену пам'ять: `GC.GetAllocatedBytesForCurrentThread()` до і після ([StringBuilder](https://kostyl.dev/csharp/fundamentals/strings#stringbuilder)). Надрукуйте обидва числа з роздільниками розрядів (`N0`).
4. **Навмисна помилка.** Якщо введений рядок дорівнює `boom` (і хоча б один студент уже прочитаний), виконайте цикл `for (int i = 0; i <= marks[0].Length; i++)`, який підсумовує `marks[0][i]` ([зміна лічильника і вихід за межі](https://kostyl.dev/csharp/fundamentals/loops#зміна-лічильника-і-вихід-за-межі)).
5. Запустіть `dotnet run report.cs` і введіть: два коректні рядки зі своїми даними, рядок з нечисловою оцінкою (`Шевчук;Тарас;8,x`), ще один коректний і порожній рядок. Зробіть скріншот. Потім запустіть знову, введіть один коректний рядок і `boom`, зробіть другий скріншот.

![Зразок для N = 0: звіт, пропущений рядок і замір пам'яті](hw_screens/hw3/3-1-run.png)

![Зразок для N = 0: IndexOutOfRangeException після boom](hw_screens/hw3/3-2-boom.png)

**Відповіді:**

1. Обчисліть за формулою `n(n + 1)` байтів (кожен символ — 2 байти, на кроці `i` копіюється `i` символів) пам'ять для вашого `size` і порівняйте з виміряною для `+=`. Чому виміряне число трохи більше за обчислене і чому `StringBuilder` виділив у сотні разів менше?
2. Який індекс і яка довжина масиву `marks[0]` у вашому запуску `boom`, на якій ітерації цикл кинув виняток і чому runtime не прочитав «сусідню» пам'ять, як це зробив би C++ ([індекс, довжина і межі](https://kostyl.dev/csharp/fundamentals/arrays#індекс-довжина-і-межі))?
