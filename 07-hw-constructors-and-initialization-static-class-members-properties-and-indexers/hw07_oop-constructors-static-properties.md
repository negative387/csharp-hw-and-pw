# Домашнє завдання 7. Конструктори, статичні члени й властивості

Охоплює лекції [21. Конструктори й ініціалізація](https://kostyl.dev/csharp/oop/constructors), [22. Статичні члени, const і readonly](https://kostyl.dev/csharp/oop/static-members) і [23. Властивості](https://kostyl.dev/csharp/oop/properties-fields), із повторенням класів, методів і винятків з попередніх лекцій. Тема продовжує ДЗ 6: кузня героїв, крамниця та квести гільдії.

## Правила

- **Ваш номер N** — той самий номер у списку групи (`1…35`), що й у ДЗ 1–6. Від нього залежать числа в завданнях.
- **Рівні.** Виконайте або рівні 1 і 2 разом, або лише рівень 3 (він замінює перші два).
- **Робоча папка.** Створіть папку `hw7-<прізвище>-<N>` латиницею, наприклад `hw7-bondar-07`, і виконуйте все в ній. Шлях до папки має бути видно на скріншотах.
- **Обмеження.** Використовуйте лише те, що вже було в лекціях: без успадкування, інтерфейсів і LINQ. **Відкритих полів не пишіть**: дані, видимі ззовні, — це властивості.
- **Скріншоти.** На кожному видно команду запуску і результат. Де в завданні є `echo "exit=$?"`, видно і код завершення, як на зразках. Назви файлів: `1-1-run.png`, `1-2-ctor.png`, `1-3-setter.png`, `2-1-run.png`, `2-2-errors.png`, `2-3-uml.png` (або `3-1-run.png`, `3-2-usage.png`, `3-3-cctor.png`, `3-4-uml.png`).
- **Письмові відповіді** — 2–4 речення своїми словами з посиланням на ваші числа.
- **Здача** — репозиторій GitHub або архів `.zip`: `README.md` (відповіді + посилання на скріншоти), файли `.cs` і `.csproj` (без папок `bin/` і `obj/`), папка `screenshots/`.
- **Зразки скріншотів.** Нижче для кожного кроку є зразок вигляду для вигаданого `N = 0` (його немає в списку групи). Ваші числа відрізняються, бо залежать від вашого `N` і ваших даних. Зразок показує лише, що саме має бути видно на вашому скріншоті.
- **Оболонка.** Команди з `echo "exit=$?"` — для bash/zsh. У PowerShell код завершення — `$LASTEXITCODE`.

---

## Рівень 1. Кузня героїв: конструктори, `static` і властивості

1. Створіть у папці `level1/` [file-based програму](https://kostyl.dev/csharp/fundamentals/first-program-and-tooling#file-based-програми-dotnet-run-appcs) `forge_check.cs` і впишіть свій номер `N`:

```csharp
const int N = 0; // ваш номер у списку

// static-властивість належить типу (лекція 22)
Console.WriteLine($"героїв на старті: {Hero.Created}");

// перевантажені конструктори й this(...) (лекція 21)
Hero novice = new Hero("Лучник");
Hero veteran = new Hero("Паладин", 10 + N % 5);
Console.WriteLine(novice.Card);
Console.WriteLine(veteran.Card);

try
{
    new Hero("   ", 3);
}
catch (ArgumentException ex)
{
    Console.WriteLine($"відмова: {ex.ParamName}, героїв створено: {Hero.Created}");
}

// властивості (лекція 23)
novice.Level += 100;
Console.WriteLine($"{novice.Name}: рівень {novice.Level} із {Hero.MaxLevel}");
veteran.Earn(40 + N);
bool first = veteran.TrySpend(50);
bool second = veteran.TrySpend(50);
Console.WriteLine($"покупки: {first}, {second}; золото {veteran.Gold}");

// конструктор копіювання (лекція 21)
Hero clone = new Hero(veteran);
clone.Learn("вогонь");
clone.Level++;
Console.WriteLine(veteran.Card);
Console.WriteLine(clone.Card);

// ініціалізатор об'єкта, required та init
Weapon bow = new Weapon { Name = "  Лук  ", Damage = 12 + N % 6 };
Weapon knife = new Weapon { Name = "Кинджал" };
bow.Damage += 3;
Console.WriteLine($"[{bow.Name}] {bow.Damage}, [{knife.Name}] {knife.Damage}");

class Hero
{
    public const int MaxLevel = 20;
    private readonly List<string> _skills = [];

    public static int Created { get; private set; }

    public int Id { get; }
    public string Name { get; }
    public int StartLevel { get; }

    public int Level
    {
        get;
        set => field = Math.Clamp(value, 1, MaxLevel);
    }

    public int Gold { get; private set; }
    public int Power => Level * 10 + _skills.Count * 5;
    public string Card => $"#{Id} {Name}: рівень {Level} (старт {StartLevel}), сила {Power}, навичок {_skills.Count}";

    public Hero(string name) : this(name, 1)
    {
    }

    public Hero(string name, int level)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        Created++;
        Id = Created;
        Name = name;
        Level = level;
        StartLevel = Level;
    }

    public Hero(Hero other) : this(other.Name, other.StartLevel)
    {
        Level = other.Level;
        Gold = other.Gold;
        _skills = new List<string>(other._skills);
    }

    public void Learn(string skill) => _skills.Add(skill);

    public void Earn(int amount)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(amount);
        Gold += amount;
    }

    public bool TrySpend(int price)
    {
        if (price > Gold)
        {
            return false;
        }
        Gold -= price;
        return true;
    }
}

class Weapon
{
    public required string Name { get; init => field = value.Trim(); }
    public int Damage { get; set; } = 5;
}
```

2. Запустіть `dotnet run forge_check.cs; echo "exit=$?"` і зробіть скріншот `1-1-run.png`.

![Зразок для N = 0: вивід forge_check.cs](https://files.catbox.moe/cqtr3r.png)

3. **Навмисна помилка.** Після рядка `Console.WriteLine(novice.Card);` додайте `Hero ghost = new Hero();`, запустіть програму і зробіть скріншот `1-2-ctor.png`. Приберіть доданий рядок.

![Зразок для N = 0: помилка CS1729 — конструктора без параметрів немає](https://files.catbox.moe/p51hd0.png)

4. **Навмисна помилка.** Перед рядком `bool first = veteran.TrySpend(50);` додайте `veteran.Gold = 1000;`, запустіть програму і зробіть скріншот `1-3-setter.png`. Приберіть доданий рядок.

![Зразок для N = 0: помилка CS0272 під час запису властивості з private set](https://files.catbox.moe/v634fy.png)

**Відповіді:**

1. Чому після невдалого `new Hero("   ", 3)` лічильник `Hero.Created` не збільшився ([перевірка даних](https://kostyl.dev/csharp/oop/constructors#перевірка-даних))? Який `Id` отримав `clone` і чому саме такий? Який конструктор фактично виконав присвоєння під час `new Hero("Лучник")` ([this(...)](https://kostyl.dev/csharp/oop/constructors#this))?
2. Чому після `novice.Level += 100` рівень дорівнює `20` і які accessor-и виконав цей рядок ([коли виконуються accessor-и](https://kostyl.dev/csharp/oop/properties-fields#коли-виконуються-accessor-и))? Що вийшло з двома покупками для вашого `N`? Чому `veteran.Earn(...)` змінює золото, а `veteran.Gold = 1000` не компілюється ([private set](https://kostyl.dev/csharp/oop/properties-fields#private-set))?
3. Чому навичка «вогонь» не з'явилася у `veteran` і що надрукувалося б, якби було `_skills = other._skills` ([конструктор копіювання](https://kostyl.dev/csharp/oop/constructors#конструктор-копіювання))? Чому `Лук` надруковано без пробілів і звідки в кинджала урон `5` ([ключове слово field](https://kostyl.dev/csharp/oop/properties-fields#ключове-слово-field))?

---

## Рівень 2. Крамниця

1. Створіть у папці `level2/` файл `shop.cs` (~170 рядків) із `const int N = 0;`, статичним класом `ShopRules` і класами `Product` та `Buyer`.

**`static class ShopRules`** — [статичний клас](https://kostyl.dev/csharp/oop/static-members#статичний-клас):

| Член | Що робить |
|---|---|
| `const int MaxDiscount = 30` | найбільша дозволена знижка |
| `static readonly string Currency = "зол."` | назва валюти |
| `static int GuildDiscount { get; }` | знижка для гільдії; значення `10` задає [статичний конструктор](https://kostyl.dev/csharp/oop/static-members#статичний-конструктор) |
| `static int Revenue { get; private set; }` | виручка крамниці |
| `static int Apply(int price, int percent)` | `percent` від `0` до `MaxDiscount` (`ThrowIfNegative`, `ThrowIfGreaterThan`), повертає `price - price * percent / 100` |
| `static void Register(int amount)` | додає додатну суму до `Revenue` |

**`Product`:**

| Член | Що робить |
|---|---|
| `static int Created { get; private set; }` | скільки товарів створено |
| `Id`, `Name` | лише `get`; `Id` береться з лічильника |
| `Price` | властивість з `field`: у `set` — `ThrowIfNegativeOrZero` |
| `Stock` | `{ get; private set; }` |
| `Info` | обчислювана: `#1 Зілля: 20 зол., залишок 5` |
| `Product(string name, int price, int stock)` | перевіряє ім'я, ціну й залишок (`ThrowIfNegative`); лічильник збільшує **лише після перевірок** |
| `Product(string name, int price)` | через `this(...)`, залишок `1` |
| `void Remove(int count)` | зменшує залишок; `count` додатний і не більший за `Stock` |

**`Buyer`** (без власних конструкторів, заповнюється [ініціалізатором](https://kostyl.dev/csharp/oop/properties-fields#init-і-required)):

| Член | Що робить |
|---|---|
| `Name` | `required`, `{ get; init; }` |
| `Gold` | `required`, `{ get; set; }` з `field`, від'ємне значення заборонене |
| `Guild` | `{ get; init; } = ""` |
| `Spent` | `{ get; private set; }` |
| `Discount` | обчислювана: `0` без гільдії, інакше `ShopRules.GuildDiscount` |
| `Info` | `Олена: золото 30, витрачено 120, знижка 0%` |
| `bool TryBuy(Product product, int count)` | вартість — `ShopRules.Apply(product.Price * count, Discount)`; якщо товару чи золота не вистачає, повертає `false` і **нічого не змінює**; інакше `Remove`, зменшує `Gold`, збільшує `Spent`, викликає `Register` |

2. Основна частина програми:
   - створює масив `shelf` із трьох товарів: `Зілля` (ціна `20 + N`, залишок `5`), `Щит` (`60 + N % 10`, залишок `1`), `Карта` (ціна `15`, конструктор із двома параметрами);
   - створює покупців: `Олена` (золото `150 + N * 2`) і `Тарас` (золото `40`, гільдія `Вовки`);
   - друкує `товарів створено: X` та `Info` кожного товару;
   - проводить покупки: Олена — `Зілля` x3, Олена — `Щит` x1, Тарас — `Щит` x1, Тарас — `Карта` x1, Олена — `Зілля` x5. Для цього напишіть метод `static void Purchase(Buyer buyer, Product product, int count)`, який друкує `Олена купує Зілля x3: так` або `ні`;
   - друкує `Info` обох покупців і всіх товарів;
   - тричі перевіряє захист, кожен виклик в окремому `try`/`catch`: `new Product("", 10)`, `shelf[0].Price = -5`, `ShopRules.Apply(100, 50)`. Відмову друкує в `Console.Error` як `відмова: Тип (ParamName)`;
   - друкує `товарів створено: X, виручка: Y зол.` і повертає кількість відмов як код завершення.
3. Запустіть `dotnet run shop.cs; echo "exit=$?"` і зробіть скріншот `2-1-run.png`.

![Зразок для N = 0: покупки, три відмови і код завершення 3](https://files.catbox.moe/oqogm7.png)

4. **Навмисні помилки.** Перед рядком `int refused = 0;` (або перед першим `try`) додайте три рядки, запустіть програму і зробіть скріншот `2-2-errors.png`. Потім приберіть їх.

```csharp
Product.Created = 100;
olena.Name = "Ірина";
Buyer ghost = new Buyer { Gold = 10 };
```

![Зразок для N = 0: помилки CS0272, CS8852 і CS9035](https://files.catbox.moe/d39mau.png)

5. **UML.** Намалюйте [діаграму класів](https://kostyl.dev/csharp/oop/properties-fields#властивості-на-діаграмі-uml) `ShopRules`, `Product`, `Buyer` (PlantUML або від руки): конструктори, позначки `+` і `-`, [статичні члени](https://kostyl.dev/csharp/oop/static-members#static-члени-на-діаграмі-uml) підкреслено (`{static}`), біля властивостей — `{get; private set}`, `{get; init}` тощо, обчислювані з `/`. Збережіть як `2-3-uml.png`.

Зразок позначень на **іншому** прикладі (лампа й вимикач):

![Зразок UML-нотації: класи Lamp і Switch](https://files.catbox.moe/d5wzeu.png)

**Відповіді:**

1. Які покупки вдалися для вашого `N` і чому решта — ні? Чому `TryBuy` перевіряє залишок і золото **до** будь-яких змін: що зіпсувалося б, якби `Gold -= cost` стояло перед перевіркою залишку?
2. Що забороняє кожна з трьох помилок кроку 4: `CS0272`, `CS8852`, `CS9035` ([де можна записати властивість](https://kostyl.dev/csharp/oop/properties-fields#де-можна-записати-властивість), [required](https://kostyl.dev/csharp/oop/properties-fields#required))?
3. Чому після відмови `new Product("", 10)` товарів і далі `3`? Чому `MaxDiscount` можна оголосити `const`, а властивість `GuildDiscount` задає статичний конструктор, і скільки разів він виконується ([const чи static readonly](https://kostyl.dev/csharp/oop/static-members#const-чи-static-readonly))?

---

## Рівень 3. Дошка квестів гільдії

Замінює рівні 1 і 2. Створіть консольний проєкт `level3/quest-board/` командою `dotnet new console -o level3/quest-board`. У `Program.cs` (~270 рядків) — `const int N = 0;`, статичний клас `GameConfig` і класи `Quest`, `QuestBoard`, `Hero`.

1. **`static class GameConfig`.**
   - `const int MaxXp = 500`, `static readonly string Currency = "зол."`.
   - `private static readonly Dictionary<string, int> _rewards = []`; [статичний конструктор](https://kostyl.dev/csharp/oop/static-members#статичний-конструктор) друкує `  ініціалізація GameConfig` і заповнює нагороди: `легкий` — 50, `середній` — 120, `важкий` — 300.
   - `IsKnown(string difficulty)` і `Reward(string difficulty)`.
2. **`Quest`.**
   - `static int Created { get; private set; }`; `Id`, `Title`, `Difficulty`, `Xp` — лише `get`; `HeroName` (спочатку `""`) та `IsDone` — `private set`.
   - Обчислювані: `IsTaken`, `Reward` (з `GameConfig`), `Status` (`вільний`, `у роботі: Тарас`, `виконав(ла) Олена`) та `Info` (`#1 Щури [легкий] досвід 40, нагорода 50 зол. — вільний`).
   - **Закритий** конструктор `Quest(string title, string difficulty, int xp)` і [конструктор копіювання](https://kostyl.dev/csharp/oop/constructors#конструктор-копіювання) `Quest(Quest other)`, який зберігає `Id` і не чіпає лічильник.
   - `static bool TryParse(string raw, out Quest? quest)` — [фабричний метод](https://kostyl.dev/csharp/oop/constructors#закритий-конструктор-і-фабричні-методи) для `Назва:складність:досвід`: три частини й непорожня назва, потім досвід — ціле від `1` до `MaxXp`, потім відома складність. На помилці повертає `false` без винятків.
   - `Assign(string heroName)` — якщо квест уже взято, `InvalidOperationException($"квест #{Id} уже взято")`.
   - `Finish(string heroName)` — чужий квест: `квест #1 не належить герою Тарас`; повторно: `квест #1 уже виконано`.
3. **`QuestBoard`** (`private readonly List<Quest> _quests`).
   - `Owner` — `required`, `{ get; init; }`; `Bonus` — `init` з `field`, обрізається до `0…50` (`Math.Clamp`).
   - `DoneCount` — обчислювана властивість (цикл).
   - `Add(Quest)`, `Get(int id)` (якщо квесту немає — `InvalidOperationException($"квесту #{id} немає на дошці")`), `Print()`.
   - `Snapshot()` — глибока копія: нова дошка й нова копія кожного квесту.
4. **`Hero`** — клас із [первинним конструктором](https://kostyl.dev/csharp/oop/constructors#первинний-конструктор) `Hero(string name, int maxActive)`.
   - `maxActive` має бути додатним (перевірка в початковому значенні поля через допоміжний `static` метод).
   - `Name` — лише `get`; `Motto` — `{ get; init; } = "вперед"`; `Xp`, `Gold` — `private set`; `Level` — обчислювана: `1 + Xp / 100`.
   - `Take(Quest quest)` — якщо квестів у роботі вже `maxActive`, `InvalidOperationException($"{Name} вже має X з Y квестів")`, інакше `Assign`.
   - `Complete(Quest quest, int bonus)` — спочатку `Finish`, потім нараховує досвід, золото (`Reward + bonus`) і звільняє місце.
   - `Info` — `Олена («вперед»): рівень 2, досвід 130, золото 170, квестів у роботі 1/2`.
5. **Основна частина.**
   - Без аргументів друкує в `Console.Error` рядок `використання: dotnet run -- Назва:складність:досвід ...` і повертає `2`. До `GameConfig` у цій гілці не звертайтеся.
   - Друкує `старт`. Створює дошку (`Owner = "Гільдія Вовків"`, `Bonus = N % 7 * 5`) і героїв: `Олена` (`maxActive = 2`), `Тарас` (`1 + N % 2`, девіз `спершу думай`).
   - Кожен аргумент розбирає через `TryParse`: невдачу друкує в `Console.Error` як `пропущено: «аргумент»`. Потім `Print()`.
   - Напишіть `static void TryTake(QuestBoard board, Hero hero, int id, ref int refused)` і `TryComplete(...)`: успіх друкується як `Олена бере квест #1` або `Олена виконує квест #1`, `InvalidOperationException` — як `відмова: ...` у `Console.Error` зі збільшенням лічильника.
   - Дії по черзі: Олена бере 1, 2, 3; Тарас бере 2, 3, 4, 99; `Snapshot()`; Олена виконує 1; Олена виконує 1 ще раз; Тарас виконує 1; Олена виконує 2; Олена бере 4.
   - Знову `Print()`, `Info` обох героїв, `виконано: X, у копії: Y`, `квестів створено: X, пропущено: Y, відмов: Z`. Код завершення `1`, якщо були пропущені аргументи, інакше `0`.
6. Запустіть `dotnet run -- Щури:легкий:40 Міст:середній:<90 + N> Дракон:важкий:400 Гриби:легкий:30 Ліс:казковий:10 Тінь:важкий:900 Порожньо; echo "exit=$?"` і зробіть скріншот `3-1-run.png`.

![Зразок для N = 0: дошка квестів, відмови, копія та підсумок](https://files.catbox.moe/nui4fw.png)

7. Запустіть без аргументів: `dotnet run; echo "exit=$?"` і зробіть скріншот `3-2-usage.png`.

![Зразок для N = 0: використання і код завершення 2](https://files.catbox.moe/03rtdx.png)

8. **Навмисна помилка.** У статичному конструкторі замініть `300` на `int.Parse("300x")`, запустіть команду з кроку 6 і зробіть скріншот `3-3-cctor.png`. Поверніть `300` назад.

![Зразок для N = 0: TypeInitializationException зі статичного конструктора](https://files.catbox.moe/nz10aa.png)

9. **UML.** Намалюйте [діаграму класів](https://kostyl.dev/csharp/oop/constructors#конструктори-на-діаграмі-uml) усіх чотирьох типів (PlantUML або від руки): конструктори, позначки `+` і `-`, `{static}`, біля властивостей — доступні accessor-и, обчислювані з `/`, зв'язки з кратністю. Збережіть як `3-4-uml.png`.

Зразок позначень на **іншому** прикладі (лампа й вимикач):

![Зразок UML-нотації: класи Lamp і Switch](https://files.catbox.moe/d5wzeu.png)

**Відповіді:**

1. Чому в кроці 7 немає рядка `ініціалізація GameConfig`, а в кроці 6 він з'явився після `старт`, а не до нього ([порядок ініціалізації типу](https://kostyl.dev/csharp/oop/static-members#порядок-ініціалізації-типу))? Чи запустило б ініціалізацію саме лише звернення до `GameConfig.MaxXp` і чому ([const](https://kostyl.dev/csharp/oop/static-members#const))?
2. Які дії відхилено для вашого `N`? Чому в копії дошки кількість виконаних квестів інша, ніж в оригіналі, і що надрукувалося б, якби `Snapshot()` додавав ті самі об'єкти `Quest`? Чому аргумент `Тінь:важкий:900` не зайняв номер квесту?
3. Який виняток, який `InnerException` і який код завершення ви отримали в кроці 8 ([виняток у статичному конструкторі](https://kostyl.dev/csharp/oop/static-members#виняток-у-статичному-конструкторі))? Чому `static readonly` словник `_rewards` можна заповнювати ([readonly захищає змінну](https://kostyl.dev/csharp/oop/static-members#readonly-захищає-змінну-а-не-обєкт))?
