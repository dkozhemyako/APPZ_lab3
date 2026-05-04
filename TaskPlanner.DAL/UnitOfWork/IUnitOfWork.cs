using TaskPlanner.DAL.Entities;
using TaskPlanner.DAL.Repositories;

namespace TaskPlanner.DAL.UnitOfWork;

public interface IUnitOfWork : IDisposable
{
    IGenericRepository<ProjectEntity> Projects { get; }
    IGenericRepository<TaskEntity> Tasks { get; }

    Task<int> SaveChangesAsync();
}