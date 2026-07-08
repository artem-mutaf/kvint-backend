using KVINT.Core.Entities;
using KVINT.Infrasctructure.Data;
using KVINT.Services.Auth;
using KVINT.Services.Auth.Repositories;
using Microsoft.EntityFrameworkCore;

namespace KVINT.Infrasctructure.Repositories;

public class ProductImageRepository : GenericRepository<ProductImage>, IProductImageRepository
{
    public ProductImageRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<ProductImage>> GetByProductIdAsync(int productId)
    {
        return await _dbSet
            .Where(pi => pi.ProductId == productId)
            .OrderBy(pi => pi.DisplayOrder)
            .ThenBy(pi => pi.Id)
            .ToListAsync();
    }

    public async Task<ProductImage?> GetMainImageAsync(int productId)
    {
        return await _dbSet
            .FirstOrDefaultAsync(pi => pi.ProductId == productId && pi.IsMain);
    }

    public async Task UpdateDisplayOrdersAsync(IEnumerable<ProductImage> images)
    {
        foreach (var image in images)
        {
            _dbSet.Update(image);
        }
    }
}