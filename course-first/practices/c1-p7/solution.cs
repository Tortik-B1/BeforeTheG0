// задание первое
Book book1 = new Book();
Book book2 = new Book("Мертвые души");
Book book3 = new Book("Мастер и Маргарита", "Булгаков");
Book book4 = new Book("Война и мир", "Толстой", 1225);

book1.PrintInfo();
book2.PrintInfo();
book3.PrintInfo();
book4.PrintInfo();

// задание второе
Car car1 = new Car();
Car car2 = new Car("Toyota");
Car car3 = new Car("BMW", "X5");

Console.WriteLine($"{car1.Brand} {car1.Model}, скорость: {car1.Speed}");
Console.WriteLine($"{car2.Brand} {car2.Model}, скорость: {car2.Speed}");
Console.WriteLine($"{car3.Brand} {car3.Model}, скорость: {car3.Speed}");

// задание третье
var p1 = new Player("Alex", 5);
var p2 = new Player("Alex", 5);
var p3 = p1;

p1.PrintInfo();
p2.PrintInfo();

Console.WriteLine(p1 == p2);
Console.WriteLine(p1 == p3);
Console.WriteLine(p1.Equals(p2));

// задание четвертое
var user = new User { Login = "admin" };
user.Password = "12345";
Console.WriteLine(user.CheckPassword("12345"));
user.Password = "";

class Book
{
    public string title;
    public string author;
    public int pages;

    public Book(){
        title = "Неизвестно";
        author = "Неизвестно";
        pages = 0;
    }

    public Book(string title){
        this.title = title;
        author = "Неизвестно";
        pages = 0;
    }

    public Book(string title, string author){
        this.title = title;
        this.author = author;
        pages = 0;
    }

    public Book(string title, string author, int pages){
        this.title = title;
        this.author = author;
        this.pages = pages;
    }

    public void PrintInfo(){
        Console.WriteLine($"Книга: {title}, автор: {author}, страниц: {pages}");
    }
}


class Car
{
    public string Brand { get; set; }
    public string Model { get; set; }
    public int Speed { get; set; }

    public Car() : this("Неизвестно", "Неизвестно"){
    }

    public Car(string brand) : this(brand, "Неизвестно"){
    }

    public Car(string brand, string model){
        Brand = brand;
        Model = model;
        Speed = 0;
    }
}


class Player
{
    public string Name;
    public int Level;

    public Player(string name, int level)
    {
        Name = name;
        Level = level;
    }

    public void PrintInfo()
    {
        Console.WriteLine($"Игрок: {Name}, уровень: {Level}");
    }

    public override bool Equals(object obj)
    {
        if (obj is Player other)
        {
            return Name == other.Name && Level == other.Level;
        }
        return false;
    }
}

class User
{
    public string Login { get; set; }
    private string password;

    public string Password
    {
        get { return password; }
        set
        {
            if (value == "")
            {
                Console.WriteLine("Ошибка");
            }
            else
            {
                password = value;
                Console.WriteLine("Пароль обновлен");
            }
        }
    }

    public bool CheckPassword(string input)
    {
        return password == input;
    }
}
