using System;
using System.Threading.Tasks;
using TaskPlanner.UI.Menu;

namespace TaskPlanner.UI.Menu.Commands;

public class CreateProjectCommand : IMenuCommand
{
    public async Task ExecuteAsync(AppContext context)
    {
        Console.Write("Project name: ");
        string? name = Console.ReadLine();

        try
        {
            var created = await context.Projects.CreateProjectAsync(name ?? "");
            Console.WriteLine($"Created: Id={created.Id}, Name={created.Name}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}