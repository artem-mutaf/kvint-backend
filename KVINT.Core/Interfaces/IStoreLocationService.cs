using KVINT.Core.DTOs.StoreLocation;

namespace KVINT.Services.Auth;

public interface IStoreLocationService
{
    Task<IEnumerable<StoreLocationDto>> GetAllAsync(bool activeOnly = true);
    Task<StoreLocationDto?> GetByIdAsync(int id);
    Task<StoreLocationDto> CreateAsync(CreateStoreLocationDto dto);
    Task<StoreLocationDto> UpdateAsync(int id, CreateStoreLocationDto dto);
    Task<bool> DeleteAsync(int id);
    Task<bool> ToggleActiveAsync(int id);
}
