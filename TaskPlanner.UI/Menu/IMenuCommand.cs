using System.Threading.Tasks;

namespace TaskPlanner.UI.Menu;

public interface IMenuCommand
{
    Task ExecuteAsync(AppContext context);
}