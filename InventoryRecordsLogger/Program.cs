using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

public interface IInventoryEntity
{
    int Id { get; }
}

public record InventoryItem(
    [property: JsonPropertyName("id")] int Id,
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("quantity")] int Quantity,
    [property: JsonPropertyName("dateAdded")] DateTime DateAdded
) : IInventoryEntity;

public class InventoryLogger<T> where T : IInventoryEntity
{
    private List<T> _log = new List<T>();
    private readonly string _filePath;

    public InventoryLogger(string filePath)
    {
        _filePath = filePath;
    }

    public void Add(T item) => _log.Add(item);

    public List<T> GetAll() => new List<T>(_log);

    public void SaveToFile()
    {
        try
        {
            string json = JsonSerializer.Serialize(_log);
            File.WriteAllText(_filePath, json);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new FileOperationException($"Failed to save file: {ex.Message}", ex);
        }
    }

    public void LoadFromFile()
    {
        try
        {
            if (!File.Exists(_filePath))
                throw new FileNotFoundException($"File not found: {_filePath}");

            string json = File.ReadAllText(_filePath);
            _log = JsonSerializer.Deserialize<List<T>>(json) ?? new List<T>();
        }
        catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException)
        {
            throw new FileOperationException($"Failed to load file: {ex.Message}", ex);
        }
    }
}

public class FileOperationException : Exception
{
    public FileOperationException(string message, Exception inner) 
        : base(message, inner) { }
}

public class InventoryApp
{
    private readonly InventoryLogger<InventoryItem> _logger;
    private const string FilePath = "inventory.json";

    public InventoryApp()
    {
        _logger = new InventoryLogger<InventoryItem>(FilePath);
    }

    public void SeedSampleData()
    {
        _logger.Add(new InventoryItem(1, "Laptop", 15, DateTime.Now.AddDays(-30)));
        _logger.Add(new InventoryItem(2, "Monitor", 25, DateTime.Now.AddDays(-15)));
        _logger.Add(new InventoryItem(3, "Keyboard", 50, DateTime.Now.AddDays(-7)));
        _logger.Add(new InventoryItem(4, "Mouse", 60, DateTime.Now.AddDays(-3)));
        _logger.Add(new InventoryItem(5, "Headphones", 30, DateTime.Now));
    }

    public void SaveData() => _logger.SaveToFile();

    public void LoadData() => _logger.LoadFromFile();

    public void PrintAllItems()
    {
        Console.WriteLine("Current Inventory:");
        foreach (var item in _logger.GetAll())
        {
            Console.WriteLine(
                $"ID: {item.Id}, " +
                $"Name: {item.Name}, " +
                $"Quantity: {item.Quantity}, " +
                $"Added: {item.DateAdded:yyyy-MM-dd}");
        }
    }
}

public class Program
{
    public static void Main()
    {
        InventoryApp app = new InventoryApp();
        
        try
        {
            // First session: seed and save data
            app.SeedSampleData();
            app.SaveData();
            Console.WriteLine("Data saved successfully.");
            
            // Simulate new session
            Console.WriteLine("\nSimulating new session...");
            InventoryApp newSession = new InventoryApp();
            
            // Load and display data
            newSession.LoadData();
            newSession.PrintAllItems();
        }
        catch (FileOperationException ex)
        {
            Console.WriteLine($"File Error: {ex.Message}");
            if (ex.InnerException != null)
                Console.WriteLine($"Details: {ex.InnerException.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Unexpected Error: {ex.Message}");
        }
    }
}