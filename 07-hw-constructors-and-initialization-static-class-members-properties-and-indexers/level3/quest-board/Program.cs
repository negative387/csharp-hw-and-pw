using System.Runtime.CompilerServices;

const int N = 7;

if (args.Length == 0)
{
    Console.Error.WriteLine("використання: dotnet run -- Назва:складність:досвід ...");
    return 2;
}

Console.WriteLine("СТАРТ");

QuestBoard board = new QuestBoard() 
{ 
    Owner = "Гільдія Вовків",
    Bonus = N % 7 * 5
};

Hero olena = new Hero("Олена", 2);
Hero taras = new Hero("Тарас", 1 + N % 2) { Motto = "спершу думай" };

int countSkip = 0;
foreach (string raw in args)
{
    Quest.TryParse(raw, out Quest? quest);

    if (quest == null)
    {
        Console.Error.WriteLine($"пропущено: \"{raw}\"");
        countSkip++;
        continue;
    } 

    board.Add(quest);
}

board.Print();

int refused = 0;

TryTake(board, olena, 1, ref refused);
TryTake(board, olena, 2, ref refused);
TryTake(board, olena, 3, ref refused);

TryTake(board, taras, 2, ref refused);
TryTake(board, taras, 3, ref refused);
TryTake(board, taras, 4, ref refused);
TryTake(board, taras, 99, ref refused);

QuestBoard snapshot = board.Snapshot();

TryComplete(board, olena, 1, ref refused);
TryComplete(board, olena, 1, ref refused);

TryComplete(board, taras, 1, ref refused);

TryComplete(board, olena, 2, ref refused);

TryTake(board, olena, 4, ref refused);

board.Print();
Console.WriteLine(olena.Info);
Console.WriteLine(taras.Info);

Console.WriteLine($"виконано: {board.DoneCount}, у копії: {snapshot.DoneCount}");
Console.WriteLine($"квестів створено: {Quest.Created}, пропущено: {countSkip}, відмов: {refused}");

if (countSkip > 0) return 1;

return 0;

static void TryTake(QuestBoard board, Hero hero, int id, ref int refused)
{
    try
    {
        hero.Take(board.Get(id));
        Console.WriteLine($"{hero.Name} бере квест #{id}");
    }
    catch (InvalidOperationException ex)
    {
        refused++;
        Console.Error.WriteLine($"відмова: {ex.Message}");
    }
}

static void TryComplete(QuestBoard board, Hero hero, int id, ref int refused)
{
    try
    {
        hero.Complete(board.Get(id), board.Bonus);
        Console.WriteLine($"{hero.Name} виконує квест #{id}");
    }
    catch (InvalidOperationException ex)
    {
        refused++;
        Console.Error.WriteLine($"відмова: {ex.Message}");
    }
}

static class GameConfig
{
    public const int MaxXp = 500;
    public static readonly string Currency = "зол.";
    private static readonly Dictionary<string, int> _rewards = [];

    static GameConfig()
    {
        Console.WriteLine("ініціалізація GameConfig");

        _rewards.Add("легкий", 50);
        _rewards.Add("середній", 120);
        _rewards.Add("важкий", 300);
    }

    public static bool IsKnown(string difficulty) => _rewards.ContainsKey(difficulty);

    public static int Reward(string difficulty)
    {
        _rewards.TryGetValue(difficulty, out int result);
        return result;
    }
}

class Quest
{
    public static int Created { get; private set; }
    public int Id { get; }
    public string Title { get; }
    public string Difficulty { get; }
    public int Xp { get; }
    public string HeroName { get; private set; } = "";
    public bool IsDone { get; private set; }

    private Quest(string title, string difficulty, int xp)
    {
        Created++;
        Id = Created;
        Title = title;
        Difficulty = difficulty;
        Xp = xp;
    }

    public Quest(Quest other)
    {
        ArgumentNullException.ThrowIfNull(other);

        Id = other.Id;
        Title = other.Title;
        Difficulty = other.Difficulty;
        Xp = other.Xp;
        HeroName = other.HeroName;
        IsDone = other.IsDone;
    }

    public bool IsTaken => !string.IsNullOrWhiteSpace(HeroName);

    public int Reward => GameConfig.Reward(Difficulty);

    public string Status
    {   get 
        {
        if (!IsTaken) return "вільний";

        if (!IsDone) return $"у роботі: {HeroName}";

        return $"виконав(ла): {HeroName}";
        }
    }

    public string Info => $"#{Id} {Title} [{Difficulty}] досвід {Xp}, нагорода {Reward} {GameConfig.Currency} - {Status}";

    public static bool TryParse(string raw, out Quest? quest)
    {
        quest = null;

        if (string.IsNullOrWhiteSpace(raw)) return false;

        string[] rawParts = raw.Split(':', StringSplitOptions.TrimEntries);

        if (rawParts.Length != 3) return false;

        if (string.IsNullOrWhiteSpace(rawParts[0])) return false;

        if (!int.TryParse(rawParts[2], out int xpInput)) return false;

        if (xpInput <= 0 || xpInput > GameConfig.MaxXp) return false;

        if (!GameConfig.IsKnown(rawParts[1])) return false;

        quest = new Quest(rawParts[0], rawParts[1], xpInput);
        return true;
    }

    public void Assign(string heroName)
    {
        if (IsTaken) throw new InvalidOperationException($"квест #{Id} уже взято");

        HeroName = heroName;
    }

    public void Finish(string heroName)
    {
        if (!string.Equals(HeroName, heroName, StringComparison.OrdinalIgnoreCase)) throw new InvalidOperationException($"квест #{Id} не належить герою {heroName}");

        if (IsDone) throw new InvalidOperationException($"квест #{Id} уже виконано");

        IsDone = true;
    }
}

class QuestBoard
{
    private readonly List<Quest> _quests = [];
    public required string Owner { get; init; }
    public int Bonus { get; init => field = Math.Clamp(value, 0, 50); }

    public int DoneCount
    {
        get
        {
            int count = 0;
            foreach (Quest quest in _quests)
            {
                if (quest.IsDone) count++;
            }
            return count;
        }
    }

    public void Add(Quest quest)
    {
        ArgumentNullException.ThrowIfNull(quest);
        if (_quests.Contains(quest)) return;

        _quests.Add(quest);
    }

    public Quest Get(int id)
    {
        foreach (Quest quest in _quests)
        {
            if (quest.Id == id) return quest;
        }
        throw new InvalidOperationException($"квесту #{id} немає на дошці");
    }

    public void Print()
    {
        Console.WriteLine("====================================================");
        Console.WriteLine($"     ДОШКА \"{Owner}\" | БОНУС: {Bonus} {GameConfig.Currency}");
        Console.WriteLine("----------------------------------------------------");
        
        if (_quests.Count == 0) Console.WriteLine("Квестів немає... :(");

        else 
        {
            foreach (Quest quest in _quests)
            {
                Console.WriteLine(quest.Info);
            }
        }
        Console.WriteLine("====================================================");
    }

    public QuestBoard Snapshot()
    {
        QuestBoard copy = new QuestBoard()
        {
            Owner = Owner,
            Bonus = Bonus
        };

        foreach (Quest quest in _quests)
        {
            Quest questCopy = new Quest(quest);
            copy.Add(questCopy);
        }

        return copy;
    }
}

class Hero(string name, int maxActive)
{
    public string Name { get; }= name;
    private int _maxActive = Positive(maxActive);
    public string Motto { get; init; } = "вперед";
    public int Xp { get; private set; }
    public int Gold { get; private set; }
    public int Level { get{ return 1 + Xp / 100; } }

    private readonly List<Quest> _quests = [];

    private static int Positive(int value)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(value);
        return value;
    }

    public void Take(Quest quest)
    {
        if (_quests.Count >= _maxActive) throw new InvalidOperationException($"{Name} вже має {_quests.Count} з {_maxActive} квестів");

        quest.Assign(Name);
        _quests.Add(quest);
    }

    public void Complete(Quest quest, int bonus)
    {
        ArgumentNullException.ThrowIfNull(quest);
        ArgumentOutOfRangeException.ThrowIfNegative(bonus);

        quest.Finish(Name);
        Xp += quest.Xp;
        Gold += quest.Reward + bonus;
        _quests.Remove(quest);
    }

    public string Info => $"{Name} (\"{Motto}\"): рівень {Level}, досвід {Xp}, золото {Gold}, квестів у роботі {_quests.Count}/{_maxActive}";
}