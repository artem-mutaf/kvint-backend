using KVINT.Core.DTOs.Product;
using KVINT.Core.Entities;

namespace KVINT.Services.Auth.Repositories;

public interface IProductRepository : IGenericRepository<Product>
{
    Task<IEnumerable<Product>> GetByCategoryIdAsync(int categoryId);
    Task<IEnumerable<Product>> GetFeaturedAsync(int count = 8);
    Task<IEnumerable<Product>> GetNewProductsAsync(int count = 8);
    Task<IEnumerable<Product>> SearchAsync(string searchTerm);
    Task<bool> IsSlugUniqueAsync(string slug, int? excludeId = null);
    Task<(IEnumerable<Product> Items, int TotalCount)> GetFilteredAsync(ProductFilterDto filter);
}