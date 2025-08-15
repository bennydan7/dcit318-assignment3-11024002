using System;
using System.Collections.Generic;

public interface IInventoryItem
{
    int Id { get; }
    string Name { get; }
    int Quantity { get; set; }
}

public class ElectronicItem : IInventoryItem
{
    public int Id { get; }
    public string Name { get; }
    public int Quantity { get; set; }
    public string Brand { get; }
    public int WarrantyMonths { get; }

    public ElectronicItem(int id, string name, int quantity, string brand, int warrantyMonths)
    {
        Id = id;
        Name = name;
        Quantity = quantity;
        Brand = brand;
        WarrantyMonths = warrantyMonths;
    }

    public override string ToString() => 
        $"[Electronic] ID: {Id}, Name: {Name}, Brand: {Brand}, Warranty: {WarrantyMonths} months, Stock: {Quantity}";
}

public class GroceryItem : IInventoryItem
{
    public int Id { get; }
    public string Name { get; }
    public int Quantity { get; set; }
    public DateTime ExpiryDate { get; }

    public GroceryItem(int id, string name, int quantity, DateTime expiryDate)
    {
        Id = id;
        Name = name;
        Quantity = quantity;
        ExpiryDate = expiryDate;
    }

    public override string ToString() => 
        $"[Grocery] ID: {Id}, Name: {Name}, Expiry: {ExpiryDate:d}, Stock: {Quantity}";
}

public class DuplicateItemException : Exception
{
    public DuplicateItemException(string message) : base(message) { }
}

public class ItemNotFoundException : Exception
{
    public ItemNotFoundException(string message) : base(message) { }
}

public class InvalidQuantityException : Exception
{
    public InvalidQuantityException(string message) : base(message) { }
}

public class InventoryRepository<T> where T : IInventoryItem
{
    private readonly Dictionary<int, T> _items = new Dictionary<int, T>();

    public void AddItem(T item)
    {
        if (_items.ContainsKey(item.Id))
        {
            throw new DuplicateItemException($"Item with ID {item.Id} already exists.");
        }
        _items[item.Id] = item;
    }

    public T GetItemById(int id)
    {
        if (_items.TryGetValue(id, out T item))
        {
            return item;
        }
        throw new ItemNotFoundException($"Item with ID {id} not found.");
    }

    public void RemoveItem(int id)
    {
        if (!_items.ContainsKey(id))
        {
            throw new ItemNotFoundException($"Cannot remove. Item with ID {id} not found.");
        }
        _items.Remove(id);
    }

    public List<T> GetAllItems() => new List<T>(_items.Values);

    public void UpdateQuantity(int id, int newQuantity)
    {
        if (newQuantity < 0)
        {
            throw new InvalidQuantityException($"Quantity {newQuantity} is invalid. Must be >= 0.");
        }

        T item = GetItemById(id);
        item.Quantity = newQuantity;
    }
}

public class WareHouseManager
{
    public readonly InventoryRepository<ElectronicItem> _electronics = new InventoryRepository<ElectronicItem>();
    public readonly InventoryRepository<GroceryItem> _groceries = new InventoryRepository<GroceryItem>();

    public void SeedData()
    {
        _electronics.AddItem(new ElectronicItem(1, "Laptop", 15, "Dell", 24));
        _electronics.AddItem(new ElectronicItem(2, "Smartphone", 30, "Samsung", 18));

        _groceries.AddItem(new GroceryItem(101, "Cereal", 50, new DateTime(2023, 12, 31)));
        _groceries.AddItem(new GroceryItem(102, "Milk", 40, new DateTime(2023, 10, 15)));
    }

    public void PrintAllItems<T>(InventoryRepository<T> repo) where T : IInventoryItem
    {
        Console.WriteLine($"All {typeof(T).Name}s:");
        foreach (var item in repo.GetAllItems())
        {
            Console.WriteLine(item);
        }
        Console.WriteLine();
    }

    public void IncreaseStock<T>(InventoryRepository<T> repo, int id, int quantity) where T : IInventoryItem
    {
        try
        {
            T item = repo.GetItemById(id);
            repo.UpdateQuantity(id, item.Quantity + quantity);
            Console.WriteLine($"Stock increased for item {id}. New quantity: {item.Quantity}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    public void RemoveItemById<T>(InventoryRepository<T> repo, int id) where T : IInventoryItem
    {
        try
        {
            repo.RemoveItem(id);
            Console.WriteLine($"Item {id} removed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}

public class Program
{
    public static void Main()
    {
        WareHouseManager manager = new WareHouseManager();
        manager.SeedData();

        Console.WriteLine("===== Grocery Items =====");
        manager.PrintAllItems(manager._groceries);

        Console.WriteLine("===== Electronic Items =====");
        manager.PrintAllItems(manager._electronics);

        Console.WriteLine("===== Exception Handling Tests =====");
        try
        {
            Console.WriteLine("Adding duplicate electronic item (ID 1):");
            manager._electronics.AddItem(new ElectronicItem(1, "Duplicate Laptop", 5, "BrandX", 12));
        }
        catch (DuplicateItemException ex)
        {
            Console.WriteLine($"Duplicate Test: {ex.Message}");
        }

        try
        {
            Console.WriteLine("\nRemoving non-existent grocery item (ID 999):");
            manager._groceries.RemoveItem(999);
        }
        catch (ItemNotFoundException ex)
        {
            Console.WriteLine($"Non-existent Removal Test: {ex.Message}");
        }

        try
        {
            Console.WriteLine("\nUpdating electronic item with negative quantity:");
            manager._electronics.UpdateQuantity(1, -10);
        }
        catch (InvalidQuantityException ex)
        {
            Console.WriteLine($"Invalid Quantity Test: {ex.Message}");
        }
    }
}