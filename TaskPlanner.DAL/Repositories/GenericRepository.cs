using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TaskPlanner.DAL.Data;
using TaskPlanner.DAL.Entities;

namespace TaskPlanner.DAL.Repositories;

public class GenericRepository<T> : IGenericRepository<T> where T : BaseEntity
{
    private readonly TaskPlannerDbContext context;
    private readonly DbSet<T> set;

    public GenericRepository(TaskPlannerDbContext context)
    {
        this.context = context;
        set = context.Set<T>();
    }

    public async Task<T?> GetByIdAsync(int id)
    {
        return await set.FirstOrDefaultAsync(e => e.Id == id);
    }

    public async Task<List<T>> GetAllAsync()
    {
        return await set.ToListAsync();
    }

    public async Task AddAsync(T entity)
    {
        await set.AddAsync(entity);
    }

    public void Update(T entity)
    {
        set.Update(entity);
    }

    public void Remove(T entity)
    {
        set.Remove(entity);
    }
}