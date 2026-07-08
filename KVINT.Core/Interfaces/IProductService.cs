using KVINT.Core.DTOs.Common;
using KVINT.Core.DTOs.Product;

namespace KVINT.Services.Auth;

public interface IProductService
{
    Task<IEnumerable<ProductDto>> GetAllAsync(bool includeInactive = false);
    Task<ProductDto?> GetByIdAsync(int id);
    Task<ProductDto?> GetBySlugAsync(string slug);
    Task<IEnumerable<ProductDto>> GetByCategoryIdAsync(int categoryId);
    Task<IEnumerable<ProductDto>> GetFeaturedAsync(int count = 8);
    Task<IEnumerable<ProductDto>> GetNewAsync(int count = 8);
    Task<IEnumerable<ProductDto>> SearchAsync(string q);
    Task<PagedResultDto<ProductDto>> GetFilteredAsync(ProductFilterDto filter);

    Task<ProductDto> CreateAsync(ProductCreateDto dto);
    Task<ProductDto> UpdateAsync(int id, ProductCreateDto dto);
    Task<bool> DeleteAsync(int id);
    Task<bool> ToggleActiveAsync(int id);
}