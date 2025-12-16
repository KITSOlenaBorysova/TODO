namespace Task.Models;

public class Task
{
    public string Title { get; set; } = "";
    public bool Status { get; set; } = false;
    public DateTime DueDate { get; set; }
    public string Category { get; set; } = "";
    public DateTime Created {get; set; } = DateTime.Now;
    public Guid Id { get; set; } = Guid.NewGuid();
}