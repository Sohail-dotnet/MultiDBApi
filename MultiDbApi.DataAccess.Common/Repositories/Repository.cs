using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using MultiDbApi.Core.Entities;
using MultiDbApi.Core.Interfaces;
using MultiDbApi.DataAccess.Common.Context;

namespace MultiDbApi.DataAccess.Common.Repositories;

public class Repository<T> : IRepository<T> where T : BaseEntity
{
    protected readonly BaseApplicationDbContext _context;
    protected readonly DbSet<T> _dbSet;

    public Repository(BaseApplicationDbContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }

    public virtual async Task<T?> GetByIdAsync(int id)
    {
        return await _dbSet.FindAsync(id);
    }

    public virtual async Task<IEnumerable<T>> GetAllAsync()
    {
        return await _dbSet.Where(e => e.IsActive).ToListAsync();
    }

    public virtual async Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate)
    {
        return await _dbSet.Where(predicate).Where(e => e.IsActive).ToListAsync();
    }

    public virtual async Task<T> AddAsync(T entity)
    {
        await _dbSet.AddAsync(entity);
        return entity;
    }

    public virtual async Task UpdateAsync(T entity)
    {
        _dbSet.Update(entity);
        await Task.CompletedTask;
    }

    public virtual async Task DeleteAsync(T entity)
    {
        entity.IsActive = false;
        await UpdateAsync(entity);
    }

    public virtual async Task<bool> ExistsAsync(int id)
    {
        return await _dbSet.AnyAsync(e => e.Id == id && e.IsActive);
    }
}