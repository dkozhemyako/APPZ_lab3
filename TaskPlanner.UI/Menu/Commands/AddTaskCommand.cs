using System;
using System.Threading.Tasks;
using TaskPlanner.BLL.Enums;
using TaskPlanner.UI.Menu;

namespace TaskPlanner.UI.Menu.Commands;

public class AddTaskCommand : IMenuCommand
{
    public async Task ExecuteAsync(AppContext context)
    {
        Console.Write("Project id: ");
        string? p = Console.ReadLine();
        if (int.TryParse(p, out int projectId) == false)
        {
            Console.WriteLine("Invalid project id.");
            return;
        }

        Console.Write("Task title: ");
        string? title = Console.ReadLine();

        Console.Write("Task description (optional): ");
        string? desc = Console.ReadLine();

        Console.Write("Priority (0=Low, 1=Medium, 2=High): ");
        string? pr = Console.ReadLine();
        if (int.TryParse(pr, out int prValue) == false || prValue < 0 || prValue > 2)
        {
            Console.WriteLine("Invalid priority.");
            return;
        }

        try
        {
            var created = await context.Tasks.AddTaskAsync(
                projectId,
                title ?? "",
                string.IsNullOrWhiteSpace(desc) ? null : desc,
                (TaskPriority)prValue
            );

            Console.WriteLine($"Created task: Id={created.Id}, Title={created.Title}, Status={created.Status}, Priority={created.Priority}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}