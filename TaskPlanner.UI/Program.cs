using Microsoft.Extensions.Configuration;
using TaskPlanner.UI.Composition;
using TaskPlanner.UI.Menu;

Console.WriteLine("Task Planner");

IConfiguration config = new ConfigurationBuilder()
    .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: false)
    .Build();

string connectionString = config.GetConnectionString("TaskPlannerDb")
    ?? throw new InvalidOperationException("Connection string 'TaskPlannerDb' not found.");

var app = AppComposition.Create(connectionString);

var context = new TaskPlanner.UI.Menu.AppContext(app.Uow, app.Projects, app.Tasks);

while (true)
{
    if (context.ShouldExit)
        break;

    PrintMenu();
    Console.Write("Choose: ");
    string? choice = Console.ReadLine();

    IMenuCommand? command = MenuCommandFactory.Create(choice);

    if (command == null)
    {
        Console.WriteLine("Unknown option.");
        continue;
    }

    await command.ExecuteAsync(context);
}

static void PrintMenu()
{
    Console.WriteLine();
    Console.WriteLine("1) Create project");
    Console.WriteLine("2) List projects");
    Console.WriteLine("3) Add task to project");
    Console.WriteLine("4) List tasks of project");
    Console.WriteLine("5) Find task by id");
    Console.WriteLine("6) Change task status");
    Console.WriteLine("7) Edit task (title/description/priority)");
    Console.WriteLine("0) Exit");
}