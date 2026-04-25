using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

public class Program
{
    static ClientRepository clientRepo;
    static OrderRepository orderRepo;

    public static async Task Main(string[] args)
    {
        clientRepo = new ClientRepository("clients.json");
        orderRepo = new OrderRepository("orders.json");
        while (true)
        {
            ShowMenu();
            var key = Console.ReadKey(true).KeyChar;
            Console.WriteLine();

            switch (key)
            {
                case '1': await AddClientAsync(); break;
                case '2': ShowAllClients(); break;
                case '3': await SearchClientsAsync(); break;
                case '4': await DeleteClientAsync(); break;
                case '5': await AddOrderAsync(); break;
                case '6': await ShowClientOrdersAsync(); break;
                case '7': await SaveAndExitAsync(); break;
                default: Console.WriteLine("Неверный выбор. Попробуйте снова."); break;
            }
            Console.WriteLine("\nНажмите любую клавишу для продолжения...");
            Console.ReadKey(true);
            Console.Clear();
        }
    }

    static void ShowMenu()
    {
        Console.WriteLine("МЕНЮ:");
        Console.WriteLine("1️:Добавить клиента");
        Console.WriteLine("2️:Показать всех клиентов");
        Console.WriteLine("3️:Поиск клиента");
        Console.WriteLine("4️:Удалить клиента");
        Console.WriteLine("5️:Добавить заказ");
        Console.WriteLine("6️:Показать заказы клиента");
        Console.WriteLine("7️:Сохранить и выйти");
        Console.Write("\nВыберите действие: ");
    }
    static async Task AddClientAsync()
    {
        Console.WriteLine("\n--- Добавление клиента ---");
        Console.Write("Имя: ");
        var name = Console.ReadLine();
        Console.Write("Email: ");
        var email = Console.ReadLine();

        var client = clientRepo.Add(name, email);
        Console.WriteLine($"✅ Клиент #{client.Id} добавлен!");
        await clientRepo.SaveAsync();
    }
    static void ShowAllClients()
    {
        Console.WriteLine("\n--- Все клиенты ---");
        var clients = clientRepo.GetAll();
        if (!clients.Any()) { Console.WriteLine("Список пуст."); return; }

        foreach (var c in clients)
            Console.WriteLine($"#{c.Id} | {c.Name} | {c.Email} | {c.CreatedAt:dd.MM.yyyy}");
    }
    static async Task SearchClientsAsync()
    {
        Console.WriteLine("\n--- Поиск клиента ---");
        Console.Write("Введите имя или email: ");
        var query = Console.ReadLine();

        var results = clientRepo.Search(query);
        if (!results.Any()) { Console.WriteLine("Ничего не найдено."); return; }

        Console.WriteLine($"\nНайдено: {results.Count}");
        foreach (var c in results)
            Console.WriteLine($"#{c.Id} | {c.Name} | {c.Email}");
    }
    static async Task DeleteClientAsync()
    {
        Console.WriteLine("\n--- Удаление клиента ---");
        ShowAllClients();
        Console.Write("\nВведите ID клиента для удаления: ");

        if (int.TryParse(Console.ReadLine(), out int id))
        {
            if (clientRepo.Delete(id))
            {
                Console.WriteLine($"Клиент #{id} удалён!");
                await clientRepo.SaveAsync();
            }
            else
                Console.WriteLine("Клиент не найден.");
        }
        else
            Console.WriteLine("Неверный формат ID.");
    }
    static async Task AddOrderAsync()
    {
        Console.WriteLine("\n--- Добавление заказа ---");
        ShowAllClients();

        Console.Write("\nID клиента: ");
        if (!int.TryParse(Console.ReadLine(), out int clientId))
        { Console.WriteLine("Неверный ID."); return; }

        var client = clientRepo.GetById(clientId);
        if (client == null) { Console.WriteLine("Клиент не найден."); return; }

        Console.Write("Описание заказа: ");
        var desc = Console.ReadLine();
        Console.Write("Сумма: ");
        if (!decimal.TryParse(Console.ReadLine(), out decimal amount))
        { Console.WriteLine("Неверная сумма."); return; }

        Console.Write("Дата выполнения (ГГГГ-ММ-ДД): ");
        if (!DateOnly.TryParse(Console.ReadLine(), out DateOnly dueDate))
        { Console.WriteLine("Неверная дата."); return; }

        var order = orderRepo.Add(clientId, desc, amount, dueDate);
        Console.WriteLine($"Заказ #{order.Id} добавлен!");
        await orderRepo.SaveAsync();
    }
    static async Task ShowClientOrdersAsync()
    {
        Console.WriteLine("\n--- Заказы клиента ---");
        ShowAllClients();

        Console.Write("\nВведите ID клиента: ");
        if (!int.TryParse(Console.ReadLine(), out int clientId))
        { Console.WriteLine("Неверный ID."); return; }

        var client = clientRepo.GetById(clientId);
        if (client == null) { Console.WriteLine("Клиент не найден."); return; }

        var orders = orderRepo.GetByClientId(clientId);
        Console.WriteLine($"\n{client.Name} — заказы:");

        if (!orders.Any()) { Console.WriteLine("  Нет заказов."); return; }

        decimal total = 0;
        foreach (var o in orders)
        {
            Console.WriteLine($"  #{o.Id} | {o.Description} | {o.Amount:C} | {o.DueDate:dd.MM.yyyy}");
            total += o.Amount;
        }
        Console.WriteLine($"Итого: {total:C}");
    }
    static async Task SaveAndExitAsync()
    {
        await clientRepo.SaveAsync();
        await orderRepo.SaveAsync();
        Console.WriteLine("\nДанные сохранены. До свидания!");
        Environment.Exit(0);
    }
}