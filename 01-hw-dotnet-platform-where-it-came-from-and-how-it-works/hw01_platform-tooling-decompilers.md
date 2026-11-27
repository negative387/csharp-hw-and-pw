# Домашнє завдання 1. Платформа .NET, інструменти, декомпіляція

Охоплює лекції [01. Платформа .NET](https://kostyl.dev/csharp/fundamentals/dotnet-platform), [02. Перша програма: SDK, CLI, IDE і дебагер](https://kostyl.dev/csharp/fundamentals/first-program-and-tooling) і [03. Декомпілятори та обфускатори](https://kostyl.dev/csharp/fundamentals/decompilers-and-obfuscators).

## Що потрібно встановити

| Що | Як встановити | Інструкція |
|---|---|---|
| .NET 10 SDK | інсталятор з [dotnet.microsoft.com](https://dotnet.microsoft.com/download/dotnet/10.0) | [Встановлення .NET 10 SDK](https://kostyl.dev/csharp/fundamentals/first-program-and-tooling#встановлення-net-10-sdk), [перевірка версій](https://kostyl.dev/csharp/fundamentals/first-program-and-tooling#перевірка-встановлених-версій) |
| IDE з дебагером | одна на вибір: [JetBrains Rider](https://www.jetbrains.com/rider/), [Visual Studio 2026](https://visualstudio.microsoft.com/), [VS Code](https://code.visualstudio.com/) з розширенням [C# Dev Kit](https://marketplace.visualstudio.com/items?itemName=ms-dotnettools.csdevkit) | [Робота в IDE](https://kostyl.dev/csharp/fundamentals/first-program-and-tooling#робота-в-ide) |
| ilspycmd — декомпілятор | `dotnet tool install -g ilspycmd` ([NuGet](https://www.nuget.org/packages/ilspycmd)) | [Інструменти](https://kostyl.dev/csharp/fundamentals/decompilers-and-obfuscators#інструменти) |
| Obfuscar — обфускатор | `dotnet tool install -g Obfuscar.GlobalTool` ([NuGet](https://www.nuget.org/packages/Obfuscar.GlobalTool)) | [Obfuscar на практиці](https://kostyl.dev/csharp/fundamentals/decompilers-and-obfuscators#obfuscar-на-практиці) |
| Git — якщо здаєте через GitHub | [git-scm.com](https://git-scm.com/downloads), репозиторій — за [інструкцією GitHub](https://docs.github.com/en/repositories/creating-and-managing-repositories/creating-a-new-repository) | — |

Якщо після `dotnet tool install -g` команда `ilspycmd` чи `obfuscar.console` не знаходиться, перезапустіть термінал. Якщо не допомогло — додайте папку глобальних інструментів у PATH: `%USERPROFILE%\.dotnet\tools` у Windows, `~/.dotnet/tools` у macOS і Linux. Якщо цієї папки немає в PATH, `dotnet` попереджає про це під час встановлення інструмента.

## Правила

- **Ваш номер N** — номер у списку групи. Від нього залежать числа в завданнях, тож результати в кожного свої. Робота, виконана з чужим N, не зараховується.
- **Рівні.** Виконайте або рівні 1 і 2 разом, або лише рівень 3: він замінює перші два.
- **Робоча папка.** Створіть папку `hw1-<прізвище>-<N>` латиницею, наприклад `hw1-bondar-07`, і виконуйте все в ній. Шлях до неї має бути видно на скріншотах: у запрошенні терміналу або в заголовку вікна IDE.
- **Скріншоти.** На кожному має бути видно команду і її результат. Назви файлів — за рівнем і кроком: `1-3-run.png`, `2-5-obfuscated.png`.
- **Письмові відповіді** — своїми словами, 2–4 речення, з посиланням на ваші числа і скріншоти. Відповідь, яка не збігається з вашими числами, не зараховується.
- **Здача** — посилання на репозиторій GitHub або архів `.zip`. Вміст:
  - `README.md` — відповіді на питання, таблиці, посилання на скріншоти;
  - папки з кодом кожного рівня;
  - `screenshots/` — усі скріншоти.
- Папки `bin/`, `obj/` і `obfuscated/` не здаються. У репозиторії додайте `.gitignore` командою `dotnet new gitignore`.

## Рівень 1. Ключ у вашій програмі

1. Виконайте `dotnet --list-sdks` і `dotnet --list-runtimes` ([перевірка встановлених версій](https://kostyl.dev/csharp/fundamentals/first-program-and-tooling#перевірка-встановлених-версій)).
2. Створіть [file-based програму](https://kostyl.dev/csharp/fundamentals/first-program-and-tooling#file-based-програми-dotnet-run-appcs) `secret.cs`, впишіть свій N:

```csharp
int n = 0; // ваш номер у списку
string key = $"HW1-{n:D2}-{n * 37 % 1000:D3}";

Console.Write("Ключ: ");
string? input = Console.ReadLine();
Console.WriteLine(Check(input, key) ? "Прийнято" : "Відхилено");

static bool Check(string? candidate, string expected)
{
    string normalized = (candidate ?? "").Trim().ToUpper();
    return normalized == expected;
}
```

3. Обчисліть свій ключ за формулою з коду. Запустіть `dotnet run secret.cs` і введіть ключ **малими літерами з пробілами на початку й у кінці**: програма має відповісти «Прийнято».
4. Зберіть дві версії ([Debug і Release](https://kostyl.dev/csharp/fundamentals/first-program-and-tooling#debug-і-release)): `dotnet build secret.cs -c Debug -o debug` і `dotnet build secret.cs -c Release -o release`.
5. Декомпілюйте три варіанти: `ilspycmd release/secret.dll`, `ilspycmd debug/secret.dll` і `ilspycmd -usepdb debug/secret.dll` ([чого декомпілятор не відновить](https://kostyl.dev/csharp/fundamentals/decompilers-and-obfuscators#чого-декомпілятор-не-відновить)). Заповніть таблицю імен змінних:

| Змінна в коді | Release | Debug | Debug + `-usepdb` |
|---|---|---|---|
| `n` | | | |
| `key` | | | |
| `input` | | | |
| `normalized` | | | |

**Скріншоти:** вивід команд з кроку 1, запуск з відповіддю «Прийнято», три виводи декомпілятора.

**Відповіді:**

1. Скільки SDK і скільки runtime встановлено на вашому комп'ютері? Чим SDK відрізняється від runtime ([SDK і runtime](https://kostyl.dev/csharp/fundamentals/first-program-and-tooling#sdk-і-runtime))?
2. Чи є в декомпільованому коді ваш ключ як готовий рядок? Як його отримати, маючи лише `.dll`?
3. Чому частини змінних немає в Release і звідки декомпілятор узяв імена в Debug без `.pdb`?

## Рівень 2. PIN під обфускатором

Ваш PIN: **1000 + N · 137 % 9000** (спочатку множення, потім остача від ділення, потім додавання).

1. Створіть проєкт `dotnet new console -n Pin` ([класичний проєкт](https://kostyl.dev/csharp/fundamentals/first-program-and-tooling#dotnet-new-console)) і замініть вміст `Program.cs`, вписавши свій N:

```csharp
const int N = 0; // ваш номер у списку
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
```

2. Відкрийте проєкт в IDE, поставте breakpoint на рядку `static bool IsCorrect…` і запустіть з дебагером ([основні інструменти дебагера](https://kostyl.dev/csharp/fundamentals/first-program-and-tooling#основні-інструменти)). Введіть неправильний PIN. Коли програма зупиниться, зробіть скріншот вікна Locals, де видно правильний PIN.
3. Зберіть Release (`dotnet build -c Release`), запустіть і введіть правильний PIN. Декомпілюйте: `ilspycmd bin/Release/net10.0/Pin.dll`.
4. Виведіть IL (`ilspycmd -il bin/Release/net10.0/Pin.dll`) і знайдіть інструкцію, яка завантажує ваш PIN ([читаємо IL](https://kostyl.dev/csharp/fundamentals/decompilers-and-obfuscators#читаємо-il-власної-програми)). Розбирати IL далі не потрібно.
5. Обфускуйте програму Obfuscar з `HideStrings` = `true` за [прикладом з лекції](https://kostyl.dev/csharp/fundamentals/decompilers-and-obfuscators#obfuscar-на-практиці) (у `obfuscar.xml` модуль `Pin.dll`). Скопіюйте `Pin.runtimeconfig.json` у `obfuscated/`, запустіть обфусковану версію і декомпілюйте її.
6. Заповніть таблицю:

| Що | До обфускації | Після обфускації |
|---|---|---|
| ім'я методу `IsCorrect` | | |
| текст «Сейф відкрито» | | |
| ваш PIN | | |

**Скріншоти:** дебагер з PIN у Locals, декомпільований код до і після обфускації з позначеним PIN, інструкція IL з PIN, запуск обфускованої програми.

**Відповіді:**

1. У коді PIN обчислюється виразом з N, а в декомпільованому коді стоїть готове число. Хто і коли його обчислив?
2. Obfuscar сховав рядки й перейменував методи. Чому ваш PIN після обфускації видно так само, як і до неї ([що обфускатор не може](https://kostyl.dev/csharp/fundamentals/decompilers-and-obfuscators#що-обфускатор-не-може))?
3. Чому для того, щоб побачити PIN, вистачило навіть дебагера, без декомпілятора?

## Рівень 3. Сейф без вихідного коду

Замінює рівні 1 і 2.

Викладач видає архів `hw01_vault.zip` з програмою Vault: `Vault.dll`, `Vault.runtimeconfig.json`, `Vault.deps.json`. Вихідного коду немає.

1. Розпакуйте архів у робочу папку. Запустіть `dotnet Vault.dll` без аргументів, потім `dotnet Vault.dll N abc` зі своїм N.
2. Декомпілюйте `Vault.dll` (`ilspycmd Vault.dll`) і розберіться, як програма перевіряє ключ ([програма, яку будемо розбирати](https://kostyl.dev/csharp/fundamentals/decompilers-and-obfuscators#програма-яку-будемо-розбирати)). Визначте, [Debug чи Release](https://kostyl.dev/csharp/fundamentals/first-program-and-tooling#debug-і-release)-збірку вам видали.
3. Обчисліть свій ключ вручну: покажіть обчислення кожної його частини для свого N. Запустіть `dotnet Vault.dll N <ключ>`: програма має надрукувати «Доступ відкрито» і ваш код підтвердження.
4. Відновіть з `Vault.dll` проєкт: `ilspycmd -p -o MyVault Vault.dll` ([навіщо декомпілятор розробнику](https://kostyl.dev/csharp/fundamentals/decompilers-and-obfuscators#навіщо-декомпілятор-розробнику)). Відкрийте його в IDE, задайте аргументи запуску `N abc` (Rider — Run Configuration → Program arguments; Visual Studio — властивості проєкту → Debug → Command line arguments; VS Code — `"args"` у `launch.json`). Поставте breakpoint на рядку `return` у методі, який будує ключ, запустіть з [дебагером](https://kostyl.dev/csharp/fundamentals/first-program-and-tooling#дебагер) і зробіть скріншот вікна Locals, де видно частини вашого ключа.
5. Зберіть `MyVault` у Release, обфускуйте [Obfuscar](https://kostyl.dev/csharp/fundamentals/decompilers-and-obfuscators#obfuscar-на-практиці) з `HideStrings` = `true` (модуль `Vault.dll` з `MyVault/bin/Release/net10.0`), скопіюйте `Vault.runtimeconfig.json` у `obfuscated/` і перевірте, що обфускована версія приймає ваш ключ.
6. Декомпілюйте обфусковану версію і знайдіть, що з алгоритму ключа лишилося видно, а що сховано. В IL обфускованої версії (`ilspycmd -il`) знайдіть одне з чисел алгоритму ([читаємо IL](https://kostyl.dev/csharp/fundamentals/decompilers-and-obfuscators#читаємо-il-власної-програми)).

**Скріншоти:** успішний запуск з кодом підтвердження, декомпільований код перевірки ключа, дебагер з частинами ключа, декомпільований код після обфускації, інструкція IL з числом алгоритму.

**Відповіді:**

1. Опишіть алгоритм побудови ключа своїми словами і наведіть обчислення для свого N.
2. Як ви визначили, Debug чи Release-збірку отримали?
3. Що з алгоритму обфускатор сховав, а що лишилося видно ([що обфускатор не може](https://kostyl.dev/csharp/fundamentals/decompilers-and-obfuscators#що-обфускатор-не-може))? Чому перевірку ключа на комп'ютері користувача неможливо надійно захистити і як це роблять правильно? 3–5 речень.
