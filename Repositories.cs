using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
public class BaseRepository<T>
{
    protected List<T> _items;
    protected readonly string _filePath;
    protected int _nextId = 1;

    protected BaseRepository(string filePath)
    {
        _filePath = filePath;
        _items = new List<T>();
        Load();
    }
    private void Load()
    {
        if (!File.Exists(_filePath)) return;
        string json = File.ReadAllText(_filePath);
        _items = JsonConvert.DeserializeObject<List<T>>(json) ?? new List<T>();
    }

    public virtual async Task SaveAsync()
    {
        string json = JsonConvert.SerializeObject(_items, Newtonsoft.Json.Formatting.Indented);
        await File.WriteAllTextAsync(_filePath, json);
    }

    public List<T> GetAll() => _items;
}
public class ClientRepository : BaseRepository<Client>
{
    public ClientRepository(string filePath) : base(filePath)
    {
        if (_items.Any())
            _nextId = _items.Cast<Client>().Max(c => c.Id) + 1;
    }

    public Client Add(string name, string email)
    {
        var client = new Client(_nextId++, name, email, DateTime.Now);
        _items.Add(client);
        return client;
    }

    public Client? GetById(int id) =>
        _items.Cast<Client>().FirstOrDefault(c => c.Id == id);
    public List<Client> Search(string query)
    {
        if (string.IsNullOrWhiteSpace(query)) return GetAll();

        var lowerQuery = query.ToLower();
        return _items.Cast<Client>()
            .Where(c => c.Name.ToLower().Contains(lowerQuery) ||
                       c.Email.ToLower().Contains(lowerQuery))
            .ToList();
    }
    public bool Delete(int id)
    {
        var client = GetById(id);
        if (client == null) return false;

        _items.Remove(client);
        return true;
    }
}
public class OrderRepository : BaseRepository<Order>
{
    public OrderRepository(string filePath) : base(filePath)
    {
        if (_items.Any())
            _nextId = _items.Cast<Order>().Max(o => o.Id) + 1;
    }

    public Order Add(int clientId, string description, decimal amount, DateOnly dueDate)
    {
        var order = new Order(_nextId++, clientId, description, amount, dueDate);
        _items.Add(order);
        return order;
    }

    public Order? GetById(int id) =>
        _items.Cast<Order>().FirstOrDefault(o => o.Id == id);
    public List<Order> GetByClientId(int clientId) =>
        _items.Cast<Order>().Where(o => o.ClientId == clientId).ToList();
    public bool Delete(int id)
    {
        var order = GetById(id);
        if (order == null) return false;

        _items.Remove(order);
        return true;
    }
}