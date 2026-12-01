// Задание 1
Animal dog = new Dog();
Animal cat = new Cat();
Animal cow = new Cow();

dog.Speak();
cat.Speak();
cow.Speak();

// Задание 2
Transport[] vehicles =
{
    new Car { Model = "Audi" },
    new Boat { Model = "Yamaha" },
    new Plane { Model = "Boeing" }
};

foreach (var v in vehicles)
{
    v.Move();
}

// Задание 3
Shape[] shapes =
{
    new Circle { Radius = 5 },
    new Square { Side = 4 },
    new Rectangle { Width = 3, Height = 6 }
};

foreach (var s in shapes)
{
    Console.WriteLine(s.GetArea());
}

// Задание 4. «Музыкальные инструменты»
Instrument[] instruments =
{
    new Guitar(),
    new Piano(),
    new Drum()
};

foreach (var i in instruments)
{
    i.Play();
}

// Задание 5
Character[] team =
{
    new Warrior { Name = "Алекс" },
    new Mage { Name = "Лия" },
    new Archer { Name = "Робин" }
};

foreach (var c in team)
{
    Console.Write($"{c.Name}: ");
    c.Attack();
}

// --- Объявление классов ---

// Классы для Задания 1
public class Animal
{
    public virtual void Speak()
    {
        Console.WriteLine("Животное издаёт звук.");
    }
}

public class Dog : Animal
{
    public override void Speak()
    {
        Console.WriteLine("Собака говорит: Гав-гав!");
    }
}

public class Cat : Animal
{
    public override void Speak()
    {
        Console.WriteLine("Кошка говорит: Мяу!");
    }
}

public class Cow : Animal
{
    public override void Speak()
    {
        Console.WriteLine("Корова говорит: Муу!");
    }
}

// Классы для Задания 2
public class Transport
{
    public string Model { get; set; }

    public virtual void Move()
    {
        Console.WriteLine($"{Model}: транспорт движется.");
    }
}

public class Car : Transport
{
    public override void Move()
    {
        base.Move();
        Console.WriteLine("Машина едет по дороге");
    }
}

public class Boat : Transport
{
    public override void Move()
    {
        base.Move();
        Console.WriteLine("Лодка плывёт по воде");
    }
}

public class Plane : Transport
{
    public override void Move()
    {
        base.Move();
        Console.WriteLine("Самолёт летит в небе");
    }
}

// Классы для Задания 3
public abstract class Shape
{
    public abstract double GetArea();
}

public class Circle : Shape
{
    public double Radius;

    public override double GetArea()
    {
        return 3.14 * Radius * Radius;
    }
}

public class Square : Shape
{
    public double Side;

    public override double GetArea()
    {
        return Side * Side;
    }
}

public class Rectangle : Shape
{
    public double Width;
    public double Height;

    public override double GetArea()
    {
        return Width * Height;
    }
}

// Классы для Задания 4
public class Instrument
{
    public virtual void Play()
    {
        Console.WriteLine("Инструмент издаёт звук");
    }
}

public class Guitar : Instrument
{
    public override void Play()
    {
        Console.WriteLine("Гитара играет аккорды");
    }
}

public class Piano : Instrument
{
    public override void Play()
    {
        Console.WriteLine("Пианино играет мелодию");
    }
}

public class Drum : Instrument
{
    public override void Play()
    {
        Console.WriteLine("Барабан бьёт ритм");
    }
}

// Классы для Задания 5
public abstract class Character
{
    public string Name { get; set; }
    public abstract void Attack();
}

public class Warrior : Character
{
    public override void Attack()
    {
        Console.WriteLine("Воин атакует мечом!");
    }
}

public class Mage : Character
{
    public override void Attack()
    {
        Console.WriteLine("Маг выпускает огненный шар!");
    }
}

public class Archer : Character
{
    public override void Attack()
    {
        Console.WriteLine("Лучник стреляет из лука!");
    }
}
