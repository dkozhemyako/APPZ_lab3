using System.Threading.Tasks;
using TaskPlanner.UI.Menu;

namespace TaskPlanner.UI.Menu.Commands;

public class ExitCommand : IMenuCommand
{
    public Task ExecuteAsync(AppContext context)
    {
        context.ShouldExit = true;
        return Task.CompletedTask;
    }
}