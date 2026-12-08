Worker[] workers = { new Manager { Name = "Анна" }, new Developer { Name = "Иван" } };

foreach (var w in workers)
{
    w.ShowInfo();
    w.Work();
}

CookingProcess[] dishes = { new Soup(), new Steak() };

foreach (var d in dishes)
{
    d.Cook();
}

public abstract class Worker
{
    public string Name {get; set;}
    public abstract void Work();
    public void ShowInfo()
    {
        Console.WriteLine($"Работник: {Name}");
    }
}

public class Manager : Worker
{
    public override void Work()
    {
        Console.WriteLine("Планирует задачи");
    }
}

public class Developer : Worker
{
    public override void Work()
    {
        Console.WriteLine("Пишет код");
    }
}

public abstract class CookingProcess
{
    public void Cook()
    {
        PrepareIngredients();
        MainCooking();
        ServeDish();
    }

    protected void PrepareIngredients()
    {
        Console.WriteLine("Подготовка ингредиентов");
    }

    protected void ServeDish()
    {
        Console.WriteLine("Подача готового блюда");
    }

    protected abstract void MainCooking();
}

public class Soup : CookingProcess
{
    protected override void MainCooking()
    {
        Console.WriteLine("Суп варится");
    }
}

public class Steak : CookingProcess
{
    protected override void MainCooking()
    {
        Console.WriteLine("Стейк жарится");
    }
}
