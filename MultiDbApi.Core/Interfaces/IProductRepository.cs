using MultiDbApi.Core.Entities;

namespace MultiDbApi.Core.Interfaces;

public interface IProductRepository : IRepository<Product>
{
    Task<IEnumerable<Product>> GetProductsByCategoryAsync(int categoryId);
    Task<Product?> GetProductWithCategoryAsync(int id);
    Task<IEnumerable<Product>> GetProductsWithCategoriesAsync();
    Task<bool> IsSkuUniqueAsync(string sku, int? excludeProductId = null);
}