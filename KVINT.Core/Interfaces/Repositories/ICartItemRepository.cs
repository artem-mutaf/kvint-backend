using KVINT.Core.Entities;

namespace KVINT.Services.Auth.Repositories;

public interface ICartItemRepository : IGenericRepository<CartItem>
{
    Task<CartItem?> GetByCartAndProductAsync(int cartId, int productId, int? variantId = null);
    Task<IEnumerable<CartItem>> GetByCartIdAsync(int cartId);
}