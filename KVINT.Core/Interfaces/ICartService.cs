using KVINT.Core.DTOs.CartItem;

namespace KVINT.Services.Auth;

public interface ICartService
{
    Task<CartDto> GetOrCreateCartAsync(int customerId);
    Task<CartDto> GetCartAsync(int customerId);
    Task<CartDto> AddItemAsync(int customerId, AddToCartDto dto);
    Task<CartDto> UpdateItemQuantityAsync(int customerId, int cartItemId, int quantity);
    Task<bool> RemoveItemAsync(int customerId, int cartItemId);
    Task ClearCartAsync(int customerId);
}