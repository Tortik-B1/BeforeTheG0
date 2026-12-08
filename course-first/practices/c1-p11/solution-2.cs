public class Program
{
    static void Main()
    {
        Client client1 = new Client("Ярослав");
        Client client2 = new Client("Владислав");

        Account acc1 = new Account("ACC-001", 1000, client1);
        Account acc2 = new Account("ACC-002", 500, client1);
        Account acc3 = new Account("ACC-003", 200, client2);

        Console.WriteLine("=== Начальное состояние ===");
        Console.WriteLine(client1);
        Console.WriteLine(client2);
        Console.WriteLine();

        acc1.Deposit(300);
        acc1.Withdraw(200);
        acc3.Withdraw(500);
        Console.WriteLine();

        acc1.Transfer(acc3, 400);
        acc2.Transfer(acc3, 1000);
        Console.WriteLine();

        Console.WriteLine("=== Состояние после операций ===");
        Console.WriteLine(acc1);
        Console.WriteLine(acc2);
        Console.WriteLine(acc3);
    }
}

public class Client
{
    public string Name { get; set; }
    public List<Account> Accounts { get; private set; }

    public Client(string name)
    {
        Name = name;
        Accounts = new List<Account>();
    }

    public override string ToString()
    {
        return $"Клиент: {Name}, количество счетов: {Accounts.Count}";
    }
}

public class Account
{
    public string AccountNumber { get; set; }
    public double Balance { get; private set; }
    public Client Owner { get; private set; }

    public Account(string accountNumber, double initialBalance, Client owner)
    {
        AccountNumber = accountNumber;
        Owner = owner;
        Balance = initialBalance >= 0 ? initialBalance : 0;
        Owner?.Accounts.Add(this);
    }

    public void Deposit(double amount)
    {
        if (amount <= 0) return;
        Balance += amount;
        Console.WriteLine($"Пополнение счёта {AccountNumber} на {amount}. Баланс: {Balance}");
    }

    // При попытке снять больше текущего баланса операция отклоняется и возвращает false
    public bool Withdraw(double amount)
    {
        if (amount <= 0 || amount > Balance)
        {
            Console.WriteLine($"Ошибка снятия со счёта {AccountNumber}: недостаточно средств или некорректная сумма.");
            return false;
        }
        Balance -= amount;
        Console.WriteLine($"Снятие со счёта {AccountNumber} на {amount}. Баланс: {Balance}");
        return true;
    }

    public bool Transfer(Account toAccount, double amount)
    {
        if (toAccount == null) return false;
        if (Withdraw(amount))
        {
            toAccount.Deposit(amount);
            Console.WriteLine($"Перевод {amount} со счёта {AccountNumber} на {toAccount.AccountNumber} выполнен.");
            return true;
        }
        return false;
    }

    public override string ToString()
    {
        return $"Счёт: {AccountNumber}, Владелец: {Owner.Name}, Баланс: {Balance}";
    }
}
