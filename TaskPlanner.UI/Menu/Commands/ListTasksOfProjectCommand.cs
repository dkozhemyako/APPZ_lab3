using System;
using System.Threading.Tasks;
using TaskPlanner.UI.Menu;

namespace TaskPlanner.UI.Menu.Commands;

public class ListTasksOfProjectCommand : IMenuCommand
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

        var tasks = await context.Tasks.GetTasksByProjectAsync(projectId);
        if (tasks.Count == 0)
        {
            Console.WriteLine("No tasks for this project.");
            return;
        }

        foreach (var t in tasks)
        {
            Console.WriteLine($"{t.Id}) {t.Title} | Status={t.Status} | Priority={t.Priority}");
        }
    }
}