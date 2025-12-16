namespace Task.Services.List;

using Task.Models;

public class TaskManager
{
    private readonly List<Task> _tasks = new();
    public void AddTask(Task task) => _tasks.Add(task);
    public void RemoveTask(int index) => _tasks.Remove(_tasks[index]);
    public void ReplaceTask(Task value, int index)
    {
        _tasks[index] = value;
    }
    public void MarkTaskDone(int index)
    {
        _tasks[index].Status = true;
    }
    public IEnumerable<Task> GetAll() => _tasks;
    public IEnumerable<Task> SortByDate()
    {
        return _tasks.OrderBy(a => a.DueDate);
    }
    public IEnumerable<Task> SortByCategory()
    {
        return _tasks.OrderBy(a => a.Category);
    }
    public int GetCompletedCount()
    {
        IEnumerable<Task> query = _tasks.Where(task => task.Status == true);
        return query.Count();
    }
    public int GetUnCompletedCount()
    {
        IEnumerable<Task> query = _tasks.Where(task => task.Status != true);
        return query.Count();
    }

    public TaskManager(List<Task> tasks)
    {
        _tasks = tasks;
    }

}