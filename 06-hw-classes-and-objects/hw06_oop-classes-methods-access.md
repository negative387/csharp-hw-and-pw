# Домашнє завдання 6. Класи, об'єкти, методи й модифікатори доступу

Охоплює лекції [19. Класи й об'єкти](https://kostyl.dev/csharp/oop/classes-objects) і [20. Методи класу й модифікатори доступу](https://kostyl.dev/csharp/oop/methods-access), із коротким повторенням `ref`, `out`, винятків і колекцій з лекцій [15](https://kostyl.dev/csharp/fundamentals/ref-out-tuples-params), [17](https://kostyl.dev/csharp/fundamentals/exceptions-basics) і [18](https://kostyl.dev/csharp/fundamentals/collections-basics). Тема всіх програм — герої, бої та інвентар.

## Правила

- **Ваш номер N** — той самий номер у списку групи (`1…35`), що й у ДЗ 1–5. Від нього залежать числа в завданнях.
- **Рівні.** Виконайте або рівні 1 і 2 разом, або лише рівень 3 (він замінює перші два).
- **Робоча папка.** Створіть папку `hw6-<прізвище>-<N>` латиницею, наприклад `hw6-bondar-07`, і виконуйте все в ній. Шлях до папки має бути видно на скріншотах.
- **Обмеження.** Використовуйте лише те, що вже було в лекціях: без власних конструкторів, властивостей, статичних полів, успадкування та LINQ. Об'єкт створюйте через `new`, а заповнюйте в статичному фабричному методі `Create`.
- **Скріншоти.** На кожному видно команду запуску і результат. Де в завданні є `echo "exit=$?"`, видно і код завершення, як на зразках. Назви файлів: `1-1-run.png`, `1-2-private.png`, `1-3-null.png`, `2-1-run.png`, `2-2-static.png`, `2-3-uml.png` (або `3-1-run.png`, `3-2-usage.png`, `3-3-leak.png`, `3-4-uml.png`).
- **Письмові відповіді** — 2–4 речення своїми словами з посиланням на ваші числа.
- **Здача** — репозиторій GitHub або архів `.zip`: `README.md` (відповіді + посилання на скріншоти), файли `.cs` і `.csproj` (без папок `bin/` і `obj/`), папка `screenshots/`.
- **Зразки скріншотів.** Нижче для кожного кроку є зразок вигляду для вигаданого `N = 0` (його немає в списку групи). Ваші числа відрізняються, бо залежать від вашого `N` і ваших даних. Зразок показує лише, що саме має бути видно на вашому скріншоті.
- **Оболонка.** Команди з `echo "exit=$?"` — для bash/zsh. У PowerShell код завершення — `$LASTEXITCODE`.

---

## Рівень 1. Об'єкти, посилання, `null` і `private`

1. Створіть у папці `level1/` [file-based програму](https://kostyl.dev/csharp/fundamentals/first-program-and-tooling#file-based-програми-dotnet-run-appcs) `hero_check.cs` і впишіть свій номер `N`:

```csharp
#pragma warning disable CS0649 // поле alive навмисно не заповнюємо: показуємо значення за замовчуванням
const int N = 0; // ваш номер у списку

// значення полів за замовчуванням (лекція 19)
Hero blank = new Hero();
Console.WriteLine($"blank: name = \"{blank.name}\", level = {blank.level}, alive = {blank.alive}, weapon is null = {blank.weapon is null}");

// присвоєння копіює посилання, а не об'єкт
Hero mage = new Hero();
mage.name = "Маг";
mage.level = N + 1;
Hero alias = mage;
alias.level += 5;
Console.WriteLine($"mage.level = {mage.level}, ReferenceEquals(mage, alias) = {ReferenceEquals(mage, alias)}");

Hero twin = new Hero();
twin.name = mage.name;
twin.level = mage.level;
Console.WriteLine($"twin: дані ті самі = {twin.name == mage.name && twin.level == mage.level}, twin == mage: {twin == mage}");

// передавання об'єкта в метод
LevelUp(mage);
Console.WriteLine($"після LevelUp: {mage.name}, рівень {mage.level}");
Replace(mage);
Console.WriteLine($"після Replace: {mage.name}, рівень {mage.level}");

// null і спільне посилання на вкладений об'єкт
Console.WriteLine($"зброя мага: {mage.weapon?.name ?? "немає"}");
Weapon staff = new Weapon();
staff.name = "Посох";
staff.damage = 10 + N % 6;
mage.weapon = staff;
twin.weapon = staff;
twin.weapon.damage += 5;
Console.WriteLine($"зброя мага: {mage.weapon.name}, урон {mage.weapon.damage}");

// масив об'єктів
Hero[] party = new Hero[3 + N % 3];
party[0] = mage;
party[1] = twin;
Console.WriteLine($"загін: місць {party.Length}, героїв {CountHeroes(party)}");

// методи і private-поле (лекція 20)
Purse purse = new Purse();
purse.Add(60).Add(40 + N);
bool first = purse.TrySpend(60);
bool second = purse.TrySpend(60);
Console.WriteLine($"покупки: {first}, {second}; залишок {purse.Gold()}");

static void LevelUp(Hero hero)
{
    hero.level++;
}

static void Replace(Hero hero)
{
    hero = new Hero();
    hero.name = "Самозванець";
    hero.level = 99;
}

static int CountHeroes(Hero[] heroes)
{
    int count = 0;
    foreach (Hero hero in heroes)
    {
        if (hero is not null)
        {
            count++;
        }
    }
    return count;
}

class Weapon
{
    public string name = "";
    public int damage;
}

class Hero
{
    public string name = "";
    public int level;
    public bool alive;
    public Weapon? weapon;
}

class Purse
{
    private int _gold;

    public Purse Add(int amount)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(amount);
        _gold += amount;
        return this;
    }

    public bool TrySpend(int price)
    {
        if (price > _gold)
        {
            return false;
        }
        _gold -= price;
        return true;
    }

    public int Gold() => _gold;
}
```

2. Запустіть `dotnet run hero_check.cs; echo "exit=$?"` і зробіть скріншот `1-1-run.png`.

![Зразок для N = 0: вивід hero_check.cs](hw_screens/hw6/1-1-run.png)

3. **Навмисна помилка.** Перед рядком `Console.WriteLine($"покупки: ...` додайте `purse._gold = 1000;`, запустіть програму і зробіть скріншот `1-2-private.png`. Приберіть доданий рядок.

![Зразок для N = 0: помилка CS0122 під час доступу до private-поля](hw_screens/hw6/1-2-private.png)

4. **Навмисна помилка.** Після рядка `Console.WriteLine($"загін: ...` додайте `party[2].level++;`, запустіть програму і зробіть скріншот `1-3-null.png`. Приберіть доданий рядок.

![Зразок для N = 0: NullReferenceException для порожнього елемента масиву](hw_screens/hw6/1-3-null.png)

**Відповіді:**

1. Скільки об'єктів `Hero` створила програма за один запуск і скільки з них досяжні через змінну `mage`? Чому `alias.level += 5` змінив `mage.level`, а `twin == mage` дорівнює `False`, хоча дані однакові ([присвоєння копіює посилання](https://kostyl.dev/csharp/oop/classes-objects#присвоєння-копіює-посилання))?
2. Чому `LevelUp` змінив рівень мага, а `Replace` — ні ([передавання об'єкта в метод](https://kostyl.dev/csharp/oop/classes-objects#передавання-обєкта-в-метод))? Чому `twin.weapon.damage += 5` видно через `mage.weapon` і яким урон був би без цього рядка?
3. Чому `new Hero[...]` не створив жодного героя і що саме лежало в `party[2]` у кроці 4 ([null](https://kostyl.dev/csharp/oop/classes-objects#null))? Яким був результат другої покупки для вашого `N` і чому `purse._gold` не можна змінити напряму, а `purse.Add(...)` — можна ([private і public](https://kostyl.dev/csharp/oop/methods-access#private-і-public))?

---

## Рівень 2. Арена: бій двох героїв

1. Створіть у папці `level2/` файл `arena.cs` (~110 рядків) із `const int N = 0;` і класом `Hero`, у якому **всі поля закриті**: `_name`, `_hp`, `_maxHp`, `_damage`.

| Член класу | Що робить |
|---|---|
| `public static Hero Create(string name, int hp, int damage)` | фабричний метод: перевіряє ім'я через `ArgumentException.ThrowIfNullOrWhiteSpace`, `hp` і `damage` — через `ArgumentOutOfRangeException.ThrowIfNegativeOrZero` |
| `Name()`, `Hp()`, `IsAlive()` | [методи-вирази](https://kostyl.dev/csharp/oop/methods-access#методи-вирази), що лише читають стан |
| `IsStrongerThan(Hero other)` | порівнює `_damage` з `other._damage` |
| `Describe()` | `Лицар: HP 100/100, урон 17` |
| `Attack(Hero target)` | атака на себе (`ReferenceEquals`) — `ArgumentException("герой не може атакувати себе")`; атакує переможений — `InvalidOperationException($"{_name} не може атакувати: HP 0")`; інакше викликає `target.TakeDamage(_damage)` |
| `Heal()` і `Heal(int amount)` | [перевантаження](https://kostyl.dev/csharp/oop/methods-access#перевантаження): без параметра лікує на 10; `amount` має бути додатним, HP не перевищує `_maxHp`, переможеного лікувати не можна |
| `private void TakeDamage(int damage)` | зменшує HP, але не нижче 0 |

2. Основна частина програми:
   - створює героїв `Лицар` (HP `100 + N`, урон `17 + N % 5`) і `Орк` (HP `90 + N * 2`, урон `14 + N % 4`), друкує `Describe()` обох і рядок `Лицар б'є сильніше: True/False`;
   - поки обидва живі, проводить раунди: Лицар атакує Орка, потім Орк (якщо ще живий) атакує Лицаря; після кожного раунду друкує `раунд 1: Лицар 86, Орк 73`;
   - друкує `переможець: ..., раундів: X`, викликає `Heal()` і `Heal(1000)` переможця, після кожного виклику друкує `Describe()`;
   - тричі перевіряє захист класу, кожен виклик в окремому `try`/`catch`: `Heal(-5)`, атака переможця на самого себе, атака переможеного на переможця. Кожна відмова друкується в `Console.Error`, для `ArgumentOutOfRangeException` — тип і `ParamName`, для інших — `Message`;
   - повертає кількість відмов як код завершення.
3. Запустіть `dotnet run arena.cs; echo "exit=$?"` і зробіть скріншот `2-1-run.png`.

![Зразок для N = 0: бій на арені, три відмови і код завершення 3](hw_screens/hw6/2-1-run.png)

4. **Навмисна помилка.** У методі `Create` замініть `result._hp = hp;` на `_hp = hp;`, запустіть програму і зробіть скріншот `2-2-static.png`. Поверніть `result.` назад.

![Зразок для N = 0: помилка CS0120 у статичному методі](hw_screens/hw6/2-2-static.png)

5. **UML.** Намалюйте [діаграму класу](https://kostyl.dev/csharp/oop/methods-access#модифікатори-на-діаграмі-uml) `Hero` (PlantUML або від руки): усі поля й методи з позначками `+` і `-`, типами параметрів і результатів, статичний метод підкреслено (у PlantUML — `{static}`). Збережіть як `2-3-uml.png`.

Зразок позначень на **іншому** прикладі (скриня й ключ):

![Зразок UML-нотації: класи Chest і Key](hw_screens/hw6/uml-example.png)

**Відповіді:**

1. Скільки раундів тривав бій для вашого `N`, хто переміг і з яким HP? Чому `IsStrongerThan` читає `other._damage`, хоча поле `private` ([private діє на рівні класу](https://kostyl.dev/csharp/oop/methods-access#private-діє-на-рівні-класу))?
2. Що означає помилка з кроку 4 і чому в `Create` немає `this` ([статичні методи](https://kostyl.dev/csharp/oop/methods-access#статичні-методи))? Чому `Create` — статичний, а `Attack` — метод екземпляра?
3. Чому `TakeDamage` зроблено `private`? Наведіть один приклад, як зіпсувався б стан героя, якби `_hp` було `public` ([чому поля не варто відкривати](https://kostyl.dev/csharp/oop/methods-access#чому-поля-не-варто-відкривати)).

---

## Рівень 3. Гільдія: інвентар і передача предметів

Замінює рівні 1 і 2. Створіть консольний проєкт `level3/guild/` командою `dotnet new console -o level3/guild`. У `Program.cs` (~260 рядків) — `const int N = 0;` і три класи. **Усі поля закриті.**

1. **Клас `Item`** (поля `_name`, `_weight`, `_power`).
   - `static Item Create(string name, int weight, int power)` — ім'я не порожнє, вага додатна, сила не від'ємна (`ThrowIfNegative`).
   - `static bool TryParse(string raw, out Item? item)` — розбирає `Назва:вага:сила`; на будь-якій помилці повертає `false`, не кидаючи винятків.
   - `Name()`, `Weight()`, `Power()`, `Describe()` (`Меч (вага 6, сила 30)`), `Copy()` (новий об'єкт із тими самими даними) — методи-вирази.
   - `Upgrade(int bonus)` — додатний бонус збільшує силу.
2. **Клас `Backpack`** (поля `List<Item> _items`, `int _maxWeight`).
   - `SetMaxWeight`, `MaxWeight()`, `Count()`, `Weight()` (сума ваг циклом), `CanAdd(Item)`, `TryAdd(Item)`, `Remove(Item)`.
   - `Items()` — повертає **копію** списку ([не віддавайте внутрішній стан](https://kostyl.dev/csharp/oop/methods-access#не-віддавайте-внутрішній-стан)).
   - `Find(string name)` і `Find(int minPower)` — перевантаження; повертають `Item?` (перший за назвою або перший із силою не меншою за `minPower`).
   - `static Item? FindIn(List<Item> items, string name)` — пошук у довільному списку.
   - `Strongest()` — найсильніший предмет або `null`, якщо рюкзак порожній.
   - `Clone()` — [глибока копія](https://kostyl.dev/csharp/oop/classes-objects#присвоєння-копіює-посилання): новий рюкзак і новий кожен предмет.
3. **Клас `Hero`** (поля `_name`, `_backpack`).
   - `static Hero Create(string name, int maxWeight)`.
   - `Take(Item)`, `Count()`, `Items()`, `Strongest()`, `Find(int minPower)`, `Snapshot()` (повертає `Clone()` рюкзака), `Report()`.
   - `static void Transfer(Hero from, Hero to, string itemName)` — передача самому собі кидає `ArgumentException`; відсутній предмет або брак місця в отримувача — `InvalidOperationException`. **Якщо передача не вдалася, жоден рюкзак не змінюється.**
4. **Основна частина.**
   - Без аргументів друкує в `Console.Error` рядок `використання: dotnet run -- Назва:вага:сила ...` і повертає `2`.
   - Герої: `Олена` (ліміт ваги `15 + N % 5`) і `Тарас` (`5 + N % 4`).
   - Кожен аргумент розбирає через `TryParse`: невдачу друкує як `пропущено: «аргумент»`, а предмет, що не вмістився в Олену, — як `не вміщується: «Назва»` (обидва рядки в `Console.Error`). Потім `Report()` Олени.
   - Двічі поспіль передає Тарасові найсильніший предмет Олени, потім пробує передати `Молот` і `Молот` самій Олені від неї ж. Виклики передачі винесіть у метод `static void TryTransfer(Hero from, Hero to, string itemName, ref int refused)`: у разі успіху він друкує `передано: Назва`, інакше `відмова: ...` і збільшує лічильник. Потім звіти обох героїв.
   - **Копії.** Бере найсильніший предмет Олени, зберігає `Items()` і `Snapshot()`, викликає `Upgrade(10 + N % 3)` і друкує силу цього предмета в оригіналі, копії списку та глибокій копії.
   - Друкує `перший із силою від 20: Назва` (або `немає`).
   - Викликає `Items().Clear()` і друкує `після Items().Clear(): предметів X`.
   - Підсумок `прийнято: X, пропущено: Y, відмов у передачі: Z`; код завершення `1`, якщо `Y > 0`, інакше `0`.
5. Запустіть `dotnet run -- Меч:6:30 Лук:4:22 Кільце:1:<35 + N> Щит:9:15 Зілля:2:5 Камінь:0:3 Палиця; echo "exit=$?"` і зробіть скріншот `3-1-run.png`.

![Зразок для N = 0: інвентар, передачі, копії та підсумок](hw_screens/hw6/3-1-run.png)

6. Запустіть без аргументів: `dotnet run; echo "exit=$?"` і зробіть скріншот `3-2-usage.png`.

![Зразок для N = 0: використання і код завершення 2](hw_screens/hw6/3-2-usage.png)

7. **Навмисна помилка (витік стану).** Змініть `Backpack.Items()` так, щоб він повертав `_items` напряму, запустіть команду з кроку 5 і зробіть скріншот `3-3-leak.png`. Поверніть копіювання назад.

![Зразок для N = 0: після витоку рюкзак Олени порожній](hw_screens/hw6/3-3-leak.png)

8. **UML.** Намалюйте [діаграму класів](https://kostyl.dev/csharp/oop/classes-objects#клас-на-діаграмі-uml) `Hero`, `Backpack`, `Item` (PlantUML або від руки): позначки `+` і `-`, статичні методи підкреслено (`{static}`), зв'язки з кратністю. Збережіть як `3-4-uml.png`.

Зразок позначень на **іншому** прикладі (скриня й ключ):

![Зразок UML-нотації: класи Chest і Key](hw_screens/hw6/uml-example.png)

**Відповіді:**

1. Які передачі вдалися для вашого `N`, а які ні й чому? Чому `Transfer` спочатку викликає `CanAdd` і лише потім `Remove`: що сталося б із предметом при зворотному порядку ([методи з перевірками](https://kostyl.dev/csharp/oop/methods-access#методи-з-перевірками))?
2. Які три значення сили надрукував рядок після `Upgrade`? Чому копія списку «побачила» зміну, а глибока копія — ні, і чому при цьому `Items().Clear()` не зачепив рюкзак ([об'єкти в масивах і колекціях](https://kostyl.dev/csharp/oop/classes-objects#обєкти-в-масивах-і-колекціях))?
3. Що змінилося у виводі кроку 7? Чому `private` біля `_items` не захистив список ([не віддавайте внутрішній стан](https://kostyl.dev/csharp/oop/methods-access#не-віддавайте-внутрішній-стан))?
