using Microsoft.EntityFrameworkCore;
using TaskPlanner.DAL.Entities;

namespace TaskPlanner.DAL.Data;

public class TaskPlannerDbContext : DbContext
{
    public DbSet<ProjectEntity> Projects { get; set; } = null!;
    public DbSet<TaskEntity> Tasks { get; set; } = null!;

    public TaskPlannerDbContext(DbContextOptions<TaskPlannerDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ProjectEntity>()
            .HasMany(p => p.Tasks)
            .WithOne(t => t.Project)
            .HasForeignKey(t => t.ProjectId);

        base.OnModelCreating(modelBuilder);
    }
}