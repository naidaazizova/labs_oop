using System;
using System.Collections.Generic;
using System.Linq;

public class Product // класс товара
{
    public int Id { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }
    public int Quantity { get; set; }

    public Product(int id, string name, decimal price, int quantity)
    {
        Id = id;
        Name = name;
        Price = price;
        Quantity = quantity;
    }

    public override string ToString()
    {
        return $"{Id}. {Name} - {Price:C} (Осталось: {Quantity})";
    }
}

public class Coin // класс монеты
{
    public decimal Denomination { get; set; }
    public int Count { get; set; }

    public Coin(decimal denomination, int count)
    {
        Denomination = denomination;
        Count = count;
    }
}

public class VendingMachine  // главный класс вендиногового автомата
{
    private List<Product> products;
    private List<Coin> coins;
    private decimal currentBalance;
    private decimal totalRevenue;

    public VendingMachine()
    {
        products = new List<Product>();
        coins = new List<Coin>();
        currentBalance = 0;
        totalRevenue = 0;
        
        InitializeCoins();
        InitializeProducts();
    }

    private void InitializeCoins()
    {
        coins.Add(new Coin(1, 10));
        coins.Add(new Coin(2, 10));
        coins.Add(new Coin(5, 10));
        coins.Add(new Coin(10, 10));
    }

    private void InitializeProducts()
    {
        products.Add(new Product(1, "Сок яблоко-виноград", 70, 10));
        products.Add(new Product(2, "Сухарики со вкусом сметаны", 35, 15));
        products.Add(new Product(3, "Круассан 7 days", 45, 10));
        products.Add(new Product(4, "Вода", 30, 20));
    }

    public void DisplayProducts()
    {
        Console.WriteLine("\n=== Доступные товары ===");
        foreach (var product in products)
        {
            Console.WriteLine(product);
        }
        Console.WriteLine("======================");
    }

    public void InsertCoin()
    {
        Console.WriteLine("\n=== Внесение монет ===");
        Console.WriteLine("Доступные номиналы: 1, 2, 5, 10");
        Console.Write("Введите номинал монеты: ");
        
        if (decimal.TryParse(Console.ReadLine(), out decimal denomination))
        {
            var coin = coins.FirstOrDefault(c => c.Denomination == denomination);
            if (coin != null)
            {
                coin.Count++;
                currentBalance += denomination;
                Console.WriteLine($"Внесено: {denomination:C}");
                Console.WriteLine($"Текущий баланс: {currentBalance:C}");
            }
            else
            {
                Console.WriteLine("Данный номинал монеты недопустим");
            }
        }
        else
        {
            Console.WriteLine("Неверный ввод");
        }
    }

    public void PurchaseProduct()
    {
        DisplayProducts();
        Console.Write("Выберите номер товара: ");
        
        if (int.TryParse(Console.ReadLine(), out int productId))
        {
            var product = products.FirstOrDefault(p => p.Id == productId);
            
            if (product == null)
            {
                Console.WriteLine("Товар не найден");
                return;
            }

            if (product.Quantity <= 0)
            {
                Console.WriteLine("Товар закончился");
                return;
            }

            if (currentBalance >= product.Price)
            {
                product.Quantity--;
                decimal change = currentBalance - product.Price;
                totalRevenue += product.Price;
                currentBalance = 0;

                Console.WriteLine($"\nВы купили: {product.Name}");
                Console.WriteLine($"Получите сдачу: {change:C}");
                
                if (change > 0)
                {
                    GiveChange(change);
                }
            }
            else
            {
                Console.WriteLine($"Недостаточно средств. Нужно: {product.Price:C}, внесено: {currentBalance:C}");
            }
        }
        else
        {
            Console.WriteLine("Неверный ввод");
        }
    }

    private void GiveChange(decimal change)
    {
        Console.WriteLine("Выдача сдачи:");
        decimal remainingChange = change;

        var sortedCoins = coins.OrderByDescending(c => c.Denomination).ToList();

        foreach (var coin in sortedCoins)
        {
            if (remainingChange <= 0) break;

            int coinsNeeded = (int)(remainingChange / coin.Denomination);
            int coinsToGive = Math.Min(coinsNeeded, coin.Count);

            if (coinsToGive > 0)
            {
                coin.Count -= coinsToGive;
                remainingChange -= coinsToGive * coin.Denomination;
                Console.WriteLine($"{coin.Denomination:C} x {coinsToGive}");
            }
        }

        if (remainingChange > 0)
        {
            Console.WriteLine($"Не удалось выдать полную сдачу. Остаток: {remainingChange:C}");
        }
    }

    public void AdminMode()
    {
        Console.WriteLine("\n=== Режим администратора ===");
        Console.Write("Введите пароль: ");
        string password = Console.ReadLine();

        if (password == "admin")
        {
            bool inAdminMode = true;
            while (inAdminMode)
            {
                Console.WriteLine("\n--- Панель администратора ---");
                Console.WriteLine("1. Пополнить ассортимент");
                Console.WriteLine("2. Собрать выручку");
                Console.WriteLine("3. Просмотреть статистику");
                Console.WriteLine("4. Выйти из администрраторского режима");
                Console.Write("Выберите действие: ");

                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        RestockProducts();
                        break;
                    case "2":
                        CollectRevenue();
                        break;
                    case "3":
                        ShowStatistics();
                        break;
                    case "4":
                        inAdminMode = false;
                        break;
                    default:
                        Console.WriteLine("Неверный выбор");
                        break;
                }
            }
        }
        else
        {
            Console.WriteLine("Неверный пароль");
        }
    }

    private void RestockProducts()
    {
        Console.WriteLine("\n--- Пополнение ассортимента ---");
        DisplayProducts();
        
        Console.Write("Введите ID товара для пополнения: ");
        if (int.TryParse(Console.ReadLine(), out int productId))
        {
            var product = products.FirstOrDefault(p => p.Id == productId);
            if (product != null)
            {
                Console.Write($"Введите количество для добавления к {product.Name}: ");
                if (int.TryParse(Console.ReadLine(), out int quantity) && quantity > 0)
                {
                    product.Quantity += quantity;
                    Console.WriteLine($"Товар пополнен. Новое количество: {product.Quantity}");
                }
                else
                {
                    Console.WriteLine("Неверное количество");
                }
            }
            else
            {
                Console.WriteLine("Товар не найден");
            }
        }
        else
        {
            Console.WriteLine("Неверный формат ID");
        }
    }

    private void CollectRevenue()
    {
        Console.WriteLine($"\nСобрано выручки: {totalRevenue:C}");
        totalRevenue = 0;
        Console.WriteLine("Выручка обнулена");
    }

    private void ShowStatistics()
    {
        Console.WriteLine("\n--- Статистика ---");
        Console.WriteLine($"Общая выручка: {totalRevenue:C}");
        Console.WriteLine("Остатки монет:");
        foreach (var coin in coins)
        {
            Console.WriteLine($"{coin.Denomination:C}: {coin.Count} шт.");
        }
        DisplayProducts();
    }

    public decimal GetCurrentBalance()
    {
        return currentBalance;
    }
}

// Главная программа
class Program
{
    static void Main(string[] args)
    {
        VendingMachine vendingMachine = new VendingMachine();
        bool isRunning = true;

        Console.WriteLine("=== ВЕНДИНГОВЫЙ АВТОМАТ ===");

        while (isRunning)
        {
            Console.WriteLine("\n--- ГЛАВНОЕ МЕНЮ ---");
            Console.WriteLine($"Текущий баланс: {vendingMachine.GetCurrentBalance():C}");
            Console.WriteLine("1. Просмотреть товары");
            Console.WriteLine("2. Внести монеты");
            Console.WriteLine("3. Купить товар");
            Console.WriteLine("4. Режим администратора");
            Console.WriteLine("5. Выход");
            Console.Write("Выберите действие: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    vendingMachine.DisplayProducts();
                    break;
                case "2":
                    vendingMachine.InsertCoin();
                    break;
                case "3":
                    vendingMachine.PurchaseProduct();
                    break;
                case "4":
                    vendingMachine.AdminMode();
                    break;
                case "5":
                    isRunning = false;
                    Console.WriteLine("До свидания!");
                    break;
                default:
                    Console.WriteLine("Неверный выбор, попробуйте снова");
                    break;
            }
        }
    }
}