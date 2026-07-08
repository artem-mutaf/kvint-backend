using KVINT.Core.Entities;
using KVINT.Core.Enums;
using KVINT.Infrasctructure.Data;
using KVINT.Services.Auth.Repositories;
using Microsoft.EntityFrameworkCore;

namespace KVINT.Infrasctructure.Repositories;

public class CartRepository : GenericRepository<Cart>, ICartRepository
{
    public CartRepository(ApplicationDbContext context) : base(context) { }

    public async Task<Cart?> GetActiveCartByCustomerIdAsync(int customerId)
    {
        return await _dbSet
            .Include(c => c.Items)
            .ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(c => c.CustomerId == customerId && c.Status == CartStatus.Active);
    }

    public async Task<Cart?> GetCartWithItemsAsync(int cartId)
    {
        return await _dbSet
            .Include(c => c.Items)
            .ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(c => c.Id == cartId);
    }

    public async Task ClearCartItemsAsync(int cartId)
    {
        await _context.CartItems
            .Where(ci => ci.CartId == cartId)
            .ExecuteDeleteAsync();
    }
}