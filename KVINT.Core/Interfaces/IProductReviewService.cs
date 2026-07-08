using KVINT.Core.DTOs.Review;

namespace KVINT.Services.Auth;

public interface IProductReviewService
{
    Task<IEnumerable<ProductReviewDto>> GetByProductIdAsync(int productId, bool approvedOnly = true);
    Task<IEnumerable<ProductReviewDto>> GetByCustomerIdAsync(int customerId);
    Task<ProductReviewDto> CreateAsync(int customerId, CreateProductReviewDto dto);
    Task<bool> ApproveAsync(int reviewId);
    Task<bool> DeleteAsync(int reviewId);
    Task<ProductReviewDto> AddSellerResponseAsync(int reviewId, string response);
}
