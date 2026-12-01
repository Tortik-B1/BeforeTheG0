# Задание практики 01.12
Задание 1. «Животные»
1. Создайте базовый класс Animal с виртуальным методом:
public virtual void Speak()
{
    Console.WriteLine("Животное издаёт звук.");
}


2. Создайте классы-наследники:
Dog -- выводит "Собака говорит: Гав-гав!";
Cat -- "Кошка говорит: Мяу!";
Cow -- "Корова говорит: Муу!".


Пример использования:
Animal dog = new Dog();
Animal cat = new Cat();
Animal cow = new Cow();

dog.Speak();
cat.Speak();
cow.Speak();


Результат:
Собака говорит: Гав-гав!
Кошка говорит: Мяу!
Корова говорит: Муу!

Задание 2. «Транспорт»
1. Создайте базовый класс Transport:
public class Transport
{
    public string Model { get; set; }

    public virtual void Move()
    {
        Console.WriteLine($"{Model}: транспорт движется.");
    }
}


2. Создайте три наследника:
Car — переопределите Move(): "Машина едет по дороге";
Boat — "Лодка плывёт по воде";
Plane — "Самолёт летит в небе".
3. Добавьте вызов base.Move() в одном из них (например, в Car), чтобы показать расширение поведения.
Пример:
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


Результат:
Audi: транспорт движется.
Машина едет по дороге
Yamaha: транспорт движется.
Лодка плывёт по воде
Boeing: транспорт движется.
Самолёт летит в небе

Задание 3. «Фигуры»
1. Создайте абстрактный класс Shape:
public abstract class Shape
{
    public abstract double GetArea();
}


2. Создайте классы:
Circle с полем Radius;
Square с полем Side;
Rectangle с полями Width, Height.


3. Реализуйте метод GetArea() в каждом классе. Затем создайте массив фигур и выведите площадь каждой.
Пример:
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


Результат:
78.5
16
18

Уровень 2
Задание 4. «Музыкальные инструменты»
1. Создайте базовый класс Instrument с виртуальным методом:
public virtual void Play()
{
    Console.WriteLine("Инструмент издаёт звук");
}


2. Создайте дочерние классы:
Guitar — "Гитара играет аккорды";
Piano — "Пианино играет мелодию";
Drum — "Барабан бьёт ритм".


3. Создайте массив:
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


Результат:
Гитара играет аккорды
Пианино играет мелодию
Барабан бьёт ритм


Задание 5. «Персонажи игры»
1. Создайте базовый класс Character:
public abstract class Character
{
    public string Name { get; set; }
    public abstract void Attack();
}


2. Создайте классы:
Warrior — "Воин атакует мечом!";
Mage — "Маг выпускает огненный шар!";
Archer — "Лучник стреляет из лука!".


3. Создайте массив персонажей и переберите их:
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


Результат:
Алекс: Воин атакует мечом!
Лия: Маг выпускает огненный шар!
Робин: Лучник стреляет из лука!

