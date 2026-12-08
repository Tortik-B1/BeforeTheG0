public class Program
{
    static void Main()
    {
        List<Vehicle> vehicles = new List<Vehicle>
        {
            new Car("Toyota Camry", 210, 45, 5),
            new Car("Kia Rio", 190, 20, 5),
            new Motorcycle("Урал", 130, 15, true),
            new Motorcycle("Yamaha R1", 299, 10, false),
            new Truck("КАМАЗ", 110, 120, 20),
            new Truck("Volvo FH", 120, 60, 15)
        };

        Console.WriteLine("=== Исходное состояние ===");
        foreach (Vehicle v in vehicles)
        {
            Console.WriteLine(v);
        }
        Console.WriteLine();

        Console.WriteLine("=== Первая поездка (200 км) ===");
        foreach (Vehicle v in vehicles)
        {
            v.Move(200);
        }
        Console.WriteLine();

        Console.WriteLine("=== Вторая поездка (450 км) ===");
        foreach (Vehicle v in vehicles)
        {
            v.Move(450);
        }
        Console.WriteLine();

        Console.WriteLine("=== Итоговое состояние ===");
        foreach (Vehicle v in vehicles)
        {
            Console.WriteLine(v);
        }
    }
}

public abstract class Vehicle
{
    public string Model { get; set; }
    public double MaxSpeed { get; set; }
    public double FuelLevel { get; set; }

    public Vehicle(string model, double maxSpeed, double fuelLevel)
    {
        Model = model;
        MaxSpeed = maxSpeed;
        FuelLevel = fuelLevel >= 0 ? fuelLevel : 0;
    }

    public abstract double GetConsumptionPer100km();

    public virtual void Move(double distance)
    {
        double needed = distance / 100.0 * GetConsumptionPer100km();
        if (FuelLevel >= needed)
        {
            FuelLevel -= needed;
            Console.WriteLine($"{Model} проехал {distance} км. Осталось топлива: {FuelLevel}");
        }
        else
        {
            Console.WriteLine($"Недостаточно топлива для поездки на {distance} км");
        }
    }

    public override string ToString()
    {
        return $"Транспорт: {Model}, Макс. скорость: {MaxSpeed}, Топливо: {FuelLevel}";
    }
}

public class Car : Vehicle
{
    public int SeatsCount { get; set; }

    public Car(string model, double maxSpeed, double fuelLevel, int seatsCount)
    : base(model, maxSpeed, fuelLevel)
    {
        SeatsCount = seatsCount;
    }

    public override double GetConsumptionPer100km()
    {
        return 7.0;
    }
}

public class Motorcycle : Vehicle
{
    public bool HasSidecar { get; set; }

    public Motorcycle(string model, double maxSpeed, double fuelLevel, bool hasSidecar)
    : base(model, maxSpeed, fuelLevel)
    {
        HasSidecar = hasSidecar;
    }

    public override double GetConsumptionPer100km()
    {
        return 4.0;
    }
}

public class Truck : Vehicle
{
    public double CargoCapacity { get; set; }

    public Truck(string model, double maxSpeed, double fuelLevel, double cargoCapacity)
    : base(model, maxSpeed, fuelLevel)
    {
        CargoCapacity = cargoCapacity;
    }

    public override double GetConsumptionPer100km()
    {
        return 15.0 + CargoCapacity * 0.1;
    }
}
