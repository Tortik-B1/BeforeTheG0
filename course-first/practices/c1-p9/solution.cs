var p = new Person();
p.Name = "Алиса";
p.Age = 25;
p.Age = -5;

var acc = new BankAccount();
acc.Deposit(1000);
acc.Withdraw(300);
acc.ShowBalance();
acc.Withdraw(5000);
acc.ShowBalance();

var t = new Thermometer();
t.TemperatureCelsius = 25;
Console.WriteLine(t.TemperatureFahrenheit);
t.TemperatureCelsius = -300;

var dog = new Dog();
dog.Eat();
dog.Run();

public class Person
{
    private string name;
    private int age;

    public string Name
    {
        get { return name; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                Console.WriteLine("Имя не может быть пустым.");
                return;
            }
            name = value;
        }
    }

    public int Age
    {
        get { return age; }
        set
        {
            if (value < 0)
            {
                Console.WriteLine("Возраст не может быть отрицательным.");
                return;
            }
            age = value;
        }
    }
}

public class BankAccount
{
    private decimal balance;

    public void Deposit(decimal amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Сумма должна быть больше нуля.");
            return;
        }
        balance += amount;
    }

    public void Withdraw(decimal amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Сумма должна быть больше нуля.");
            return;
        }
        if (amount > balance)
        {
            Console.WriteLine("Недостаточно средств.");
            return;
        }
        balance -= amount;
    }

    public void ShowBalance()
    {
        Console.WriteLine($"Баланс: {balance}");
    }
}

public class Thermometer
{
    private double temperatureCelsius;

    public double TemperatureCelsius
    {
        get { return temperatureCelsius; }
        set
        {
            if (value < -273)
            {
                Console.WriteLine("Температура не может быть ниже -273.");
                return;
            }
            temperatureCelsius = value;
        }
    }

    public double TemperatureFahrenheit
    {
        get { return (temperatureCelsius * 9 / 5) + 32; }
    }
}

public class Animal
{
    protected int energy = 100;

    public void Eat()
    {
        energy += 10;
        Console.WriteLine($"Энергия: {energy}");
    }
}

public class Dog : Animal
{
    public void Run()
    {
        energy -= 20;
        Console.WriteLine($"Энергия: {energy}");
    }
}
