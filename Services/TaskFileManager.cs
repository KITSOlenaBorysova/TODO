namespace Task.Services.File;

using System.Text.Json;
using System.IO;
using Task.Models;

public class TaskRepository
{
    private readonly string _filePath;

    public TaskRepository(string filePath)
    {
        _filePath = filePath;
    }

    public List<Task> Load()
    {
        if (!File.Exists(_filePath))
            return new List<Task>();

        var json = File.ReadAllText(_filePath);
        return JsonSerializer.Deserialize<List<Task>>(json)
               ?? new List<Task>();
    }

    public void Save(List<Task> todos)
    {
        var options = new JsonSerializerOptions { WriteIndented = true };
        var json = JsonSerializer.Serialize(todos, options);
        File.WriteAllText(_filePath, json);
    }
}
