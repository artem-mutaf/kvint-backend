using KVINT.Core.Entities;

namespace KVINT.Services.Auth.Repositories;

public interface ICartRepository : IGenericRepository<Cart>
{
    Task<Cart?> GetActiveCartByCustomerIdAsync(int customerId);
    Task<Cart?> GetCartWithItemsAsync(int cartId);
    Task ClearCartItemsAsync(int cartId);
}