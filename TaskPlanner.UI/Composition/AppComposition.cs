using TaskPlanner.BLL.Interfaces;
using TaskPlanner.BLL.Services;
using TaskPlanner.DAL.Factories;
using TaskPlanner.DAL.UnitOfWork;

namespace TaskPlanner.UI.Composition;

public static class AppComposition
{
    public static (IUnitOfWork Uow, IProjectService Projects, ITaskService Tasks) Create(string connectionString)
    {
        IUnitOfWork uow = DalFactory.CreateUnitOfWork(connectionString);

        IProjectService projectService = new ProjectService(uow);
        ITaskService taskService = new TaskService(uow);

        return (uow, projectService, taskService);
    }
}