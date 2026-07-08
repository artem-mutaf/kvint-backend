using KVINT.Core.Entities;
using KVINT.Infrasctructure.Data;
using KVINT.Services.Auth.Repositories;
using Microsoft.EntityFrameworkCore;

namespace KVINT.Infrasctructure.Repositories;

public class ProductReviewRepository : GenericRepository<ProductReview>, IProductReviewRepository
{
    public ProductReviewRepository(ApplicationDbContext context) : base(context) { }

    public async Task<IEnumerable<ProductReview>> GetByProductIdAsync(int productId, bool approvedOnly = true)
    {
        var query = _dbSet.Where(r => r.ProductId == productId);
        if (approvedOnly) query = query.Where(r => r.IsApproved);
        return await query.OrderByDescending(r => r.CreatedAt).ToListAsync();
    }

    public async Task<IEnumerable<ProductReview>> GetByCustomerIdAsync(int customerId)
    {
        return await _dbSet
            .Where(r => r.CustomerId == customerId)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();
    }

    public async Task<bool> HasCustomerReviewedAsync(int customerId, int productId)
    {
        return await _dbSet.AnyAsync(r => r.CustomerId == customerId && r.ProductId == productId);
    }
}
