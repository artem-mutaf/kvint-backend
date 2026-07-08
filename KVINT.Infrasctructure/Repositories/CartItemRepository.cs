using KVINT.Core.Entities;
using KVINT.Infrasctructure.Data;
using KVINT.Services.Auth.Repositories;
using Microsoft.EntityFrameworkCore;

namespace KVINT.Infrasctructure.Repositories;

public class CartItemRepository : GenericRepository<CartItem>, ICartItemRepository
{
    public CartItemRepository(ApplicationDbContext context) : base(context) { }

    public async Task<CartItem?> GetByCartAndProductAsync(int cartId, int productId, int? variantId = null)
    {
        return await _dbSet
            .FirstOrDefaultAsync(ci => ci.CartId == cartId
                && ci.ProductId == productId
                && ci.VariantId == variantId);
    }

    public async Task<IEnumerable<CartItem>> GetByCartIdAsync(int cartId)
    {
        return await _dbSet
            .Include(ci => ci.Product)
            .Where(ci => ci.CartId == cartId)
            .ToListAsync();
    }
}