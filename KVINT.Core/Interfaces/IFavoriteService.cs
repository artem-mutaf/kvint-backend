using KVINT.Core.DTOs.Favorite;

namespace KVINT.Services.Auth;

public interface IFavoriteService
{
    Task<IEnumerable<FavoriteDto>> GetByCustomerIdAsync(int customerId);
    Task<FavoriteDto?> GetWithItemsAsync(int favoriteId);
    Task<FavoriteDto> CreateAsync(int customerId, CreateFavoriteDto dto);
    Task<bool> DeleteAsync(int favoriteId);
    Task<FavoriteDto> AddItemAsync(int favoriteId, AddFavoriteItemDto dto);
    Task<bool> RemoveItemAsync(int favoriteId, int productId);
    Task<ToggleFavoriteResultDto> ToggleAsync(int customerId, int productId);
    Task<int[]> GetFavoriteProductIdsAsync(int customerId);
}
