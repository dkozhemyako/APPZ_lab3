using System;
using System.Threading.Tasks;
using TaskPlanner.BLL.Enums;
using TaskPlanner.UI.Menu;

namespace TaskPlanner.UI.Menu.Commands;

public class EditTaskCommand : IMenuCommand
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

        Console.Write("New title: ");
        string? title = Console.ReadLine();

        Console.Write("New description (optional): ");
        string? desc = Console.ReadLine();

        Console.Write("New priority (0=Low, 1=Medium, 2=High): ");
        string? pr = Console.ReadLine();
        if (int.TryParse(pr, out int prValue) == false || prValue < 0 || prValue > 2)
        {
            Console.WriteLine("Invalid priority.");
            return;
        }

        bool ok = await context.Tasks.UpdateTaskAsync(
            taskId,
            title ?? "",
            string.IsNullOrWhiteSpace(desc) ? null : desc,
            (TaskPriority)prValue
        );

        Console.WriteLine(ok ? "Task updated." : "Error");
    }
}