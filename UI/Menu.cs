namespace Task.UI;

using Task.Models;
using Task.Services.File;
using Task.Services.List;

public class Menu
{
    private readonly TaskRepository repository;
    private readonly TaskManager manager;

    public Menu()
    {
        repository = new TaskRepository("todos.json");
        var tasks = repository.Load();
        manager = new TaskManager(tasks);
    }

    public void Run()
    {
        int done = manager.GetCompletedCount();
        int notdone = manager.GetUnCompletedCount();

        Console.WriteLine($"You have {notdone} task(s) to do and {done} task(s) done");
        while (true)
        {
            Console.WriteLine("1. Add task");
            Console.WriteLine("2. Show all tasks");
            Console.WriteLine("3. Edit task (update, mark as done, remove)");
            Console.WriteLine("0. Save and Quit");
            Console.Write("Choose: ");
            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1": AddTask(); break;
                case "2": ShowTasks(); break;
                case "3": EditTask(); break;
                case "0": repository.Save(manager.GetAll().ToList()); return;
                default: Console.WriteLine("Invalid choice"); break;
            }
        }
    }

    private void AddTask(int index=-1)
    {
        Task NewTask = new();
        
        Console.Write("Please enter task title: ");
        NewTask.Title = Console.ReadLine()?.ToLower() ?? "";

        Console.Write("Category: ");
        NewTask.Category = Console.ReadLine() ?? "";

        Console.Write("Due date (yyyy-mm-dd): ");
        DateTime.TryParse(Console.ReadLine(), out DateTime dt);
        NewTask.DueDate = dt;

        if (index == -1)
        {
            manager.AddTask(NewTask);
            Console.WriteLine("Added!\n");
        } else
        {
            manager.ReplaceTask(NewTask, index);
            Console.WriteLine("Updated!\n");
        }
    }

    private void EditTask()
    {
        int action = ChooseAction();

        if (action == 0) return;

        int index = ChooseTaskIndex();

        if (index == 0) return;

        index--;

        switch (action)
        {
            case 1: AddTask(index); break;
            case 2: MarkTaskDone(index); break;
            case 3: RemoveTask(index); break;
        }
    }

    private int ChooseTaskIndex()
    {
        while (true)
        {
            Console.WriteLine("0. Back to main menu");
            Console.Write("Enter task number:");
            string? choice = Console.ReadLine();
            int qty = manager.GetAll().Count();

            if (int.TryParse(choice, out int index) && (index >= 0) && (index <= qty))
            {
                return index;
            }

            Console.WriteLine("Invalid choice");
        }
    }    
    private int ChooseAction()
    {
        while (true)
        {
            Console.WriteLine("1. Edit task");
            Console.WriteLine("2. Mark task as done");
            Console.WriteLine("3. Remove task");
            Console.WriteLine("0. Save and Quit");
            Console.Write("Choose: ");
            string? choice = Console.ReadLine();

            if (int.TryParse(choice, out int action) && (action >= 0) && (action <= 3))
            {
                return action;
            }

            Console.WriteLine("Invalid choice");
        }
    }

    private void RemoveTask(int index)
    {
        manager.RemoveTask(index);
        Console.WriteLine("Removed! \n");
    }

    private void MarkTaskDone(int index)
    {
        manager.MarkTaskDone(index);
        Console.WriteLine("Done! \n");
    }

    private void ShowTasks()
    {
        IEnumerable<Task> tasks = manager.GetAll();

        if (tasks.Count() == 0)
        {
            Console.WriteLine("Task List is empty");
        } else
        {
            int i = 1; 
            foreach (var a in tasks)
            {
                string Status = a.Status ? "x" : " ";

                Console.WriteLine($"{i}) [{Status}] {a.Title} | {a.Category}");
                Console.WriteLine($"Do before {a.DueDate:yyyy-MM-dd}");
            }            
            Console.WriteLine("=================================");
        } 
    }
}