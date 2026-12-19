const int N = 7;

Hero knight = Hero.Create("Лицар", 100 + N, 17 + N % 5);
Hero orc = Hero.Create("Орк", 90 + N * 2, 14 + N % 4);

knight.Describe();
orc.Describe();

Console.WriteLine($"Лицар б'є сильніше: {knight.IsStrongerThan(orc)}");

int countRounds = 0;
while (knight.IsAlive() && orc.IsAlive())
{
    countRounds++;

    knight.Attack(orc);

    if (orc.IsAlive()) orc.Attack(knight);

    Console.WriteLine($"Раунд {countRounds}: {knight.Name()} {knight.Hp()}, {orc.Name()} {orc.Hp()}");
}

Hero winner = knight.IsAlive() ? knight : orc;
Console.WriteLine($"ПЕРЕМОЖЕЦЬ: {winner.Name()}, раундів: {countRounds}");

winner.Heal();
winner.Describe();
winner.Heal(1000);
winner.Describe();

int countExceptions = 0;

try
{
    winner.Heal(-5);
}
catch (ArgumentOutOfRangeException ex)
{
    countExceptions++;
    Console.Error.WriteLine($"Тип помилки: {ex.GetType()}, ParamName: {ex.ParamName}");
}

try
{
    winner.Attack(winner);
}
catch (Exception ex)
{
    countExceptions++;
    Console.Error.WriteLine($"Повідомлення помилки: {ex.Message}");
}

try
{
    orc.Attack(winner);
}
catch (Exception ex)
{
    countExceptions++;
    Console.Error.WriteLine($"Повідомлення помилки: {ex.Message}");
}

return countExceptions;

class Hero
{
    private string _name;
    private int _hp;
    private int _maxHp;
    private int _damage;

    private Hero(string name, int hp, int damage)
    {
        _name = name;
        _hp = hp;
        _maxHp = hp;
        _damage = damage;
    }

    public static Hero Create(string name, int hp, int damage)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(hp);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(damage);

        return new Hero(name, hp, damage);
    }

    public string Name() => _name;
    public int Hp() => _hp;
    public bool IsAlive() => _hp > 0;

    public bool IsStrongerThan(Hero other) => _damage > other._damage;

    public void Describe() => Console.WriteLine($"{_name}: HP {_hp}/{_maxHp}, урон {_damage}");

    public void Attack(Hero target)
    {
        if (ReferenceEquals(this, target))
        {
            throw new ArgumentException("Герой не може атакувати себе");
        }

        if (this._hp <= 0)
        {
            throw new InvalidOperationException($"{_name} не може атакувати: HP 0");
        }

        target.TakeDamage(_damage);
    }

    public void Heal() => Heal(10);

    public void Heal(int amount)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(amount);

        if (this._hp <= 0)
        {
            throw new InvalidOperationException($"{_name} не може лікуватися: HP 0");
        }

        if (_hp + amount > _maxHp) amount = _maxHp - _hp;

        _hp += amount;
    }

    private void TakeDamage(int damage)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(damage);

        if (_hp - damage < 0) damage = _hp;

        _hp -= damage;
    }
}