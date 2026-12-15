## Рівень 1. Директива `#:package`, колекції, винятки і повторення `ref`/`out`/кортежів

### Скріншоти

![1-1-run.png](screenshots/1-1-run.png)
![1-2-foreach.png](screenshots/1-2-foreach.png)

### Відповіді

1. `Count` = 10, `Capacity` = 16, розширень = 3. `Capacity` була у методі `FillAndMeasure()`, де для розміру List збільшувалась у 2 рази коли не вистачало місця (0 - 4 - 8 - 16). `Capacity` більше за `Count`, бо `Capacity` це весь розмір масиву який при недостачі розміру збільшується у 2 рази, а `Count` це просто кількість доданих елементів.
2. `TryGetValue("КАВА", out int coffeePrice)` знайшов запис `"кава"`, тому що словник з параметром `StringComparer.OrdinalIgnoreCase` ігнорує регістр слів, а `"матча"` повернув `False`, бо його немає у словнику і через те він повинен присвоїти значення за замовчуванням змінної з out int - `0`. `TryGetValue` не кидає `KeyNotFoundException`, тому що він на то і є `"Try"`, та не зупиняє програму.
3. `[finally]` надрукувалося в обох викликах, тому що він зроблений так щоб його частина коду спрацовувала завжди. Виняток в кроці 3 я отримав: `"System.InvalidOperationException: Collection was modified; enumeration operation may not execute"`, а код завершення: `-532462766`. Видаляти правильно елементи зі списку потрібно звичайним циклами з індексом, наприклад: `for()`.

## Рівень 2. Проєкт `.csproj`: облік витрат із NuGet, колекціями та аудитом вразливостей

### Скріншоти

![2-1-packages.png](screenshots/2-1-packages.png)
![2-2-run.png](screenshots/2-2-run.png)
![2-3-vuln.png](screenshots/2-3-vuln.png)

### Відповіді

1. Пакет `Humanizer.Core` підтягується автоматично, бо він потрібен для роботи `Humanizer.Core.uk`. Попередження має код `NU1903`. 'Newtonsoft.Json' оновлюється до версії найпершої безпечної версії 13.0.1 .
2. Аргументи з кроку 4 (`2-2-run.png`) потрапивши в `catch (ArgumentOutOfRangeException)`: `"Обід=-10"`, а у `catch (FormatException)`: `"їжа=abc"` та `"помилка"`. Не можна ставити `catch (Exception)` перед цими двома блоками, бо він є базовим класом для всіх винятків, а код дивится зверху вниз. Словнику `expenses` передано `StringComparer.OrdinalIgnoreCase`, щоб в порівнянні було відкинуто регістри.
