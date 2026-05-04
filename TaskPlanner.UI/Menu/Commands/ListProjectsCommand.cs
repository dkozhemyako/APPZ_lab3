using System;
using System.Threading.Tasks;
using TaskPlanner.UI.Menu;

namespace TaskPlanner.UI.Menu.Commands;

public class ListProjectsCommand : IMenuCommand
{
    public async Task ExecuteAsync(AppContext context)
    {
        var projects = await context.Projects.GetAllProjectsAsync();

        if (projects.Count == 0)
        {
            Console.WriteLine("No projects.");
            return;
        }

        foreach (var p in projects)
        {
            Console.WriteLine($"{p.Id}) {p.Name}");
        }
    }
}