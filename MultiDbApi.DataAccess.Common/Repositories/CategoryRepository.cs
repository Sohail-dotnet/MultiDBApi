using Microsoft.EntityFrameworkCore;
using MultiDbApi.Core.Entities;
using MultiDbApi.Core.Interfaces;
using MultiDbApi.DataAccess.Common.Context;

namespace MultiDbApi.DataAccess.Common.Repositories;

public class CategoryRepository : Repository<Category>, ICategoryRepository
{
    public CategoryRepository(BaseApplicationDbContext context) : base(context)
    {
    }

    public async Task<Category?> GetCategoryWithProductsAsync(int id)
    {
        return await _dbSet
            .Include(c => c.Products.Where(p => p.IsActive))
            .FirstOrDefaultAsync(c => c.Id == id && c.IsActive);
    }

    public async Task<bool> HasProductsAsync(int categoryId)
    {
        return await _context.Products
            .AnyAsync(p => p.CategoryId == categoryId && p.IsActive);
    }
}