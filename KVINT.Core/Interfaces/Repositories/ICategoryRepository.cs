using KVINT.Core.Entities;

namespace KVINT.Services.Auth.Repositories;

public interface ICategoryRepository : IGenericRepository<Category>
{
    Task<IEnumerable<Category>> GetMainCategoriesAsync();
    Task<IEnumerable<Category>> GetSubCategoriesAsync(int parentId);
    Task<Category?> GetBySlugAsync(string slug);
    Task<bool> IsSlugUniqueAsync(string slug, int? excludeId = null);
}