using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace TaskPlanner.DAL.Data;

public class TaskPlannerDbContextFactory : IDesignTimeDbContextFactory<TaskPlannerDbContext>
{
    public TaskPlannerDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<TaskPlannerDbContext>();

        optionsBuilder.UseSqlServer(
            "Server=(localdb)\\MSSQLLocalDB;Database=TaskPlannerDb;Trusted_Connection=True;MultipleActiveResultSets=true");

        return new TaskPlannerDbContext(optionsBuilder.Options);
    }
}