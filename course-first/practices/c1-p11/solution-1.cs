public class Program
{
    static void Main()
    {
        Character warrior = new Character("ярослав", 100, 25);
        Character mage = new Character("владислав", 80, 40);

        Console.WriteLine("=== Начало боя ===");
        Console.WriteLine(warrior);
        Console.WriteLine(mage);
        Console.WriteLine();

        warrior.Attack(mage);
        Console.WriteLine(mage);
        Console.WriteLine();

        mage.Attack(warrior);
        Console.WriteLine(warrior);
        Console.WriteLine();

        mage.Heal(15);
        Console.WriteLine(mage);
        Console.WriteLine();

        // 4. Воин снова атакует мага
        warrior.Attack(mage);
        Console.WriteLine(mage);
        Console.WriteLine();

        warrior.Heal(50);
        Console.WriteLine(warrior);
    }
}
public class Character
{
    private readonly int MaxHealth; //свойство для хранения предела хп, задается при создании

    public string Name {get; set;}
    public int Health {get; private set;}
    public int Damage {get; set;}

    public Character(string name, int health, int damage)
    {
        Name = name;
        Health = health;
        MaxHealth = health;
        Damage = damage;
    }

    public void Heal(int amount)
    {
        if (amount <= 0) return;
        Health += amount;
        if (Health > MaxHealth)
        {
            Health = MaxHealth;
        }
        Console.WriteLine($"{Name} восстанавливает здоровье на {amount} ед. (текущее: {Health}/{MaxHealth}).");
    }
    public void Attack(Character target)
    {
        if (target == null) return;
        target.Health -= Damage;
        if (target.Health < 0)
        {
            target.Health = 0;
        }
        Console.WriteLine($"{Name} атакует {target.Name} и наносит {Damage} ед. урона!");
    }
    public override string ToString()
    {
        return $"Имя: {Name}, Здоровье: {Health}, Урон: {Damage}";
    }
}

