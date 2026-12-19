#pragma warning disable CS0649 // поле alive навмисно не заповнюємо: показуємо значення за замовчуванням
const int N = 7; // ваш номер у списку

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