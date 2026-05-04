using TaskPlanner.UI.Menu.Commands;

namespace TaskPlanner.UI.Menu;

public static class MenuCommandFactory
{
    public static IMenuCommand? Create(string? choice)
    {
        return choice switch
        {
            "1" => new CreateProjectCommand(),
            "2" => new ListProjectsCommand(),
            "3" => new AddTaskCommand(),
            "4" => new ListTasksOfProjectCommand(),
            "5" => new FindTaskByIdCommand(),
            "6" => new ChangeTaskStatusCommand(),
            "7" => new EditTaskCommand(),
            "0" => new ExitCommand(),
            _ => null
        };
    }
}