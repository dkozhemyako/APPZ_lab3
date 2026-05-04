using System;
using System.Threading.Tasks;
using TaskPlanner.UI.Menu;

namespace TaskPlanner.UI.Menu.Commands;

public class FindTaskByIdCommand : IMenuCommand
{
    public async Task ExecuteAsync(AppContext context)
    {
        Console.Write("Task id: ");
        string? s = Console.ReadLine();

        if (int.TryParse(s, out int taskId) == false)
        {
            Console.WriteLine("Invalid task id.");
            return;
        }

        var task = await context.Tasks.FindTaskByIdAsync(taskId);
        if (task == null)
        {
            Console.WriteLine("Task not found.");
            return;
        }

        Console.WriteLine($"{task.Id}) ProjectId={task.ProjectId} | {task.Title}");
        Console.WriteLine($"   Status={task.Status} | Priority={task.Priority}");

        if (!string.IsNullOrWhiteSpace(task.Description))
            Console.WriteLine($"   Description: {task.Description}");
    }
}