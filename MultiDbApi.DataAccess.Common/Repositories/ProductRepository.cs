using Microsoft.EntityFrameworkCore;
using MultiDbApi.Core.Entities;
using MultiDbApi.Core.Interfaces;
using MultiDbApi.DataAccess.Common.Context;

namespace MultiDbApi.DataAccess.Common.Repositories;

public class ProductRepository : Repository<Product>, IProductRepository
{
    public ProductRepository(BaseApplicationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Product>> GetProductsByCategoryAsync(int categoryId)
    {
        return await _dbSet
            .Where(p => p.CategoryId == categoryId && p.IsActive)
            .Include(p => p.Category)
            .ToListAsync();
    }

    public async Task<Product?> GetProductWithCategoryAsync(int id)
    {
        return await _dbSet
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.Id == id && p.IsActive);
    }

    public async Task<IEnumerable<Product>> GetProductsWithCategoriesAsync()
    {
        return await _dbSet
            .Where(p => p.IsActive)
            .Include(p => p.Category)
            .ToListAsync();
    }

    public async Task<bool> IsSkuUniqueAsync(string sku, int? excludeProductId = null)
    {
        var query = _dbSet.Where(p => p.SKU == sku && p.IsActive);
        
        if (excludeProductId.HasValue)
        {
            query = query.Where(p => p.Id != excludeProductId.Value);
        }

        return !await query.AnyAsync();
    }
}