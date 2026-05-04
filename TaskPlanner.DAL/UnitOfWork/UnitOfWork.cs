using TaskPlanner.DAL.Data;
using TaskPlanner.DAL.Entities;
using TaskPlanner.DAL.Repositories;

namespace TaskPlanner.DAL.UnitOfWork;

public class UnitOfWork : IUnitOfWork
{
    private readonly TaskPlannerDbContext context;

    public IGenericRepository<ProjectEntity> Projects { get; }
    public IGenericRepository<TaskEntity> Tasks { get; }

    public UnitOfWork(TaskPlannerDbContext context)
    {
        this.context = context;

        Projects = new GenericRepository<ProjectEntity>(context);
        Tasks = new GenericRepository<TaskEntity>(context);
    }

    public Task<int> SaveChangesAsync()
    {
        return context.SaveChangesAsync();
    }

    public void Dispose()
    {
        context.Dispose();
    }
}