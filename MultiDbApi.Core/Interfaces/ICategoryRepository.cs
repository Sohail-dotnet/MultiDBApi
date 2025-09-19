using MultiDbApi.Core.Entities;

namespace MultiDbApi.Core.Interfaces;

public interface ICategoryRepository : IRepository<Category>
{
    Task<Category?> GetCategoryWithProductsAsync(int id);
    Task<bool> HasProductsAsync(int categoryId);
}