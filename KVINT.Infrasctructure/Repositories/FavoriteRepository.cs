using KVINT.Core.Entities;
using KVINT.Infrasctructure.Data;
using KVINT.Services.Auth.Repositories;
using Microsoft.EntityFrameworkCore;

namespace KVINT.Infrasctructure.Repositories;

public class FavoriteRepository : GenericRepository<Favorite>, IFavoriteRepository
{
    public FavoriteRepository(ApplicationDbContext context) : base(context) { }

    public async Task<IEnumerable<Favorite>> GetByCustomerIdAsync(int customerId)
    {
        return await _dbSet
            .Where(f => f.CustomerId == customerId)
            .OrderByDescending(f => f.IsDefault)
            .ThenByDescending(f => f.CreatedAt)
            .ToListAsync();
    }

    public async Task<Favorite?> GetDefaultAsync(int customerId)
    {
        return await _dbSet
            .FirstOrDefaultAsync(f => f.CustomerId == customerId && f.IsDefault);
    }

    public async Task<Favorite?> GetWithItemsAsync(int favoriteId)
    {
        return await _dbSet
            .Include(f => f.Items)
                .ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(f => f.Id == favoriteId);
    }

    public async Task<Favorite?> GetDefaultWithItemsAsync(int customerId)
    {
        return await _dbSet
            .Include(f => f.Items)
                .ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(f => f.CustomerId == customerId && f.IsDefault);
    }
}
