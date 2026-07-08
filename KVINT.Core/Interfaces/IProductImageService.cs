using KVINT.Core.DTOs.Product;

namespace KVINT.Services.Auth;

public interface IProductImageService
{
    Task<IEnumerable<ProductImageDto>> GetImagesByProductIdAsync(int productId);
    Task<ProductImageDto?> GetByIdAsync(int id);
    Task<ProductImageDto> AddImageAsync(int productId, ProductImageDto dto); // позже заменим на файл
    Task<bool> DeleteImageAsync(int imageId);
    Task<bool> SetMainImageAsync(int productId, int imageId);
    // Task UpdateDisplayOrderAsync(int productId, Dictionary<int, int> orders);
}