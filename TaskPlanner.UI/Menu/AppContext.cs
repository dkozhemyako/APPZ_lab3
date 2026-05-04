using TaskPlanner.BLL.Interfaces;
using TaskPlanner.DAL.UnitOfWork;

namespace TaskPlanner.UI.Menu;

public class AppContext
{
    public IUnitOfWork Uow { get; }
    public IProjectService Projects { get; }
    public ITaskService Tasks { get; }

    public bool ShouldExit { get; set; }

    public AppContext(IUnitOfWork uow, IProjectService projects, ITaskService tasks)
    {
        Uow = uow;
        Projects = projects;
        Tasks = tasks;
    }
}