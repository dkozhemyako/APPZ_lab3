using System;
using System.Threading.Tasks;
using TaskPlanner.BLL.Enums;
using TaskPlanner.UI.Menu;

namespace TaskPlanner.UI.Menu.Commands;

public class ChangeTaskStatusCommand : IMenuCommand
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

        Console.WriteLine("New status:");
        Console.WriteLine("0) NotStarted");
        Console.WriteLine("1) InProgress");
        Console.WriteLine("2) Completed");
        Console.Write("Choose status: ");

        string? st = Console.ReadLine();
        if (int.TryParse(st, out int statusValue) == false || statusValue < 0 || statusValue > 2)
        {
            Console.WriteLine("Invalid status.");
            return;
        }

        bool ok = await context.Tasks.ChangeStatusAsync(taskId, (TaskState)statusValue);
        Console.WriteLine(ok ? "Status changed." : "Task not found.");
    }
}