var car1 = new Car { Brand = "BMW" };
car1.Accelerate();
Console.WriteLine($"{car1.Brand} едет со скоростью {car1.Speed} км/ч");

var car2 = new Car("Toyota Camri", 50);
car2.Accelerate();
Console.WriteLine($"{car2.Brand} едет со скоростью {car2.Speed} км/ч");

var b1 = new Book { Title = "Война и мир", Author = "Л.Н.Толстой", Pages = 570 };
b1.Read(30);
b1.Read(400);
b1.Read(200);

var lib = new Library();
lib.AddBook(new Book("Искусство войны", "Сунь-Цзы", 384));
lib.AddBook(b1);
lib.PrintAllBooks();

class Car{
    public string Brand { get; set; }
    public int Speed { get; set; }

    public Car(){
    }

    public Car(string brand, int speed){
        Brand = brand;
        Speed = speed;
    }

    public void Accelerate(){
        Speed += 10;
    }
}

class Book{
    public string Title { get; set; }
    public string Author { get; set; }
    public int Pages { get; set; }
    private int readPages = 0;

    public Book(){
    }

    public Book(string title, string author, int pages){
        Title = title;
        Author = author;
        Pages = pages;
    }

    public void Read(int pages){
        if(readPages + pages <= Pages){
            readPages += pages;
            Console.WriteLine($"Вы прочитали {readPages} страниц из {Pages}");
        }
        else{
            Console.WriteLine("Нельзя прочитать больше страниц, чем есть в книге");
        }
    }
}

class Library{
    public List<Book> Books = new List<Book>();

    public void AddBook(Book book){
        Books.Add(book);
    }

    public void PrintAllBooks(){
        foreach(var book in Books){
            Console.WriteLine($"Название: {book.Title}, Автор: {book.Author}, Страниц: {book.Pages}");
        }
    }
}
