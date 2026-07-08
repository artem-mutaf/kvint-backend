using KVINT.Core.Entities;

namespace KVINT.Services.Auth.Repositories;

public interface IProductImageRepository : IGenericRepository<ProductImage>
{
    Task<IEnumerable<ProductImage>> GetByProductIdAsync(int productId);
    Task<ProductImage?> GetMainImageAsync(int productId);
    Task UpdateDisplayOrdersAsync(IEnumerable<ProductImage> images);
}