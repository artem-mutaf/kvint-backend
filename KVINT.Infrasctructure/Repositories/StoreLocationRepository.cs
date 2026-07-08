using KVINT.Core.Entities;
using KVINT.Infrasctructure.Data;
using KVINT.Services.Auth.Repositories;
using Microsoft.EntityFrameworkCore;

namespace KVINT.Infrasctructure.Repositories;

public class StoreLocationRepository : GenericRepository<StoreLocation>, IStoreLocationRepository
{
    public StoreLocationRepository(ApplicationDbContext context) : base(context) { }

    public async Task<IEnumerable<StoreLocation>> GetActiveAsync()
    {
        return await _dbSet
            .Where(s => s.IsActive)
            .OrderBy(s => s.DisplayOrder)
            .ToListAsync();
    }
}
