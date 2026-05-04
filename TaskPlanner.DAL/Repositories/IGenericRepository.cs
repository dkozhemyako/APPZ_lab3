using System.Collections.Generic;
using System.Threading.Tasks;
using TaskPlanner.DAL.Entities;

namespace TaskPlanner.DAL.Repositories;

public interface IGenericRepository<T> where T : BaseEntity
{
    Task<T?> GetByIdAsync(int id);
    Task<List<T>> GetAllAsync();
    Task AddAsync(T entity);
    void Update(T entity);
    void Remove(T entity);
}