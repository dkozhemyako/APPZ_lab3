using Microsoft.EntityFrameworkCore;
using TaskPlanner.DAL.Data;
using TaskPlanner.DAL.UnitOfWork;

namespace TaskPlanner.DAL.Factories;

public static class DalFactory
{
    public static IUnitOfWork CreateUnitOfWork(string connectionString)
    {
        var options = new DbContextOptionsBuilder<TaskPlannerDbContext>()
            .UseSqlServer(connectionString)
            .Options;

        var context = new TaskPlannerDbContext(options);
        return new UnitOfWork.UnitOfWork(context);
    }
}