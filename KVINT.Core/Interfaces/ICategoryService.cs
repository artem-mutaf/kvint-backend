using KVINT.Core.DTOs;

namespace KVINT.Services.Auth;

public interface ICategoryService
{
    Task<IEnumerable<CategoryDto>> GetAllAsync(bool includeInactive = false);
    Task<CategoryDto?> GetByIdAsync(int id);
    Task<CategoryDto?> GetBySlugAsync(string slug);
    
    Task<CategoryDto> CreateAsync(CategoryCreateDto dto);
    Task<CategoryDto> UpdateAsync(int id, CategoryCreateDto dto);
    Task<bool> DeleteAsync(int id);
    Task<bool> ToggleActiveAsync(int id);
}