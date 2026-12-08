public class Program
{
    static void Main()
    {
        List<Product> catalog = new List<Product>
        {
            new Book("Мастер и Маргарита", 850, "Михаил Булгаков"),
            new Electronics("Смартфон", 45000, 12),
            new Book("1984", 600, "Джордж Оруэлл"),
            new Electronics("Ноутбук", 95000, 24)
        };

        Console.WriteLine("=== Каталог товаров ===");
        foreach (Product product in catalog)
        {
            Console.WriteLine(product.ToString());
        }
    }
}

public class Product
{
    private string name;
    private double price;

    public string Name
    {
        get { return name; }
        set { name = value; }
    }

    public double Price
    {
        get { return price; }
        set { price = value >= 0 ? value : 0; }
    }

    public Product(string name, double price)
    {
        Name = name;
        Price = price;
    }

    public override string ToString()
    {
        return $"Товар: {Name}, Цена: {Price}";
    }
}

public class Book : Product
{
    private string author;

    public string Author
    {
        get { return author; }
        set { author = value; }
    }

    public Book(string name, double price, string author) : base(name, price)
    {
        Author = author;
    }

    public override string ToString()
    {
        return $"Книга: {Name} ({Author}), Цена: {Price}";
    }
}

public class Electronics : Product
{
    private int warrantyMonths;

    public int WarrantyMonths
    {
        get { return warrantyMonths; }
        set { warrantyMonths = value >= 0 ? value : 0; }
    }

    public Electronics(string name, double price, int warrantyMonths) : base(name, price)
    {
        WarrantyMonths = warrantyMonths;
    }

    public override string ToString()
    {
        return $"Электроника: {Name}, Гарантия: {WarrantyMonths} мес., Цена: {Price}";
    }
}
