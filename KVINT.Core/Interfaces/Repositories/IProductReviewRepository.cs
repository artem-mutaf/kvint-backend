using KVINT.Core.Entities;

namespace KVINT.Services.Auth.Repositories;

public interface IProductReviewRepository : IGenericRepository<ProductReview>
{
    Task<IEnumerable<ProductReview>> GetByProductIdAsync(int productId, bool approvedOnly = true);
    Task<IEnumerable<ProductReview>> GetByCustomerIdAsync(int customerId);
    Task<bool> HasCustomerReviewedAsync(int customerId, int productId);
}
