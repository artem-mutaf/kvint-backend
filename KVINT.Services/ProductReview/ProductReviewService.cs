using KVINT.Core.DTOs.Review;
using KVINT.Core.Exceptions;
using KVINT.Services.Auth;

namespace KVINT.Services.ProductReview;

public class ProductReviewService : IProductReviewService
{
    private readonly IUnitOfWork _unitOfWork;

    public ProductReviewService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<ProductReviewDto>> GetByProductIdAsync(int productId, bool approvedOnly = true)
    {
        var reviews = await _unitOfWork.ProductReviews.GetByProductIdAsync(productId, approvedOnly);
        return reviews.Select(MapToDto);
    }

    public async Task<IEnumerable<ProductReviewDto>> GetByCustomerIdAsync(int customerId)
    {
        var reviews = await _unitOfWork.ProductReviews.GetByCustomerIdAsync(customerId);
        return reviews.Select(MapToDto);
    }

    public async Task<ProductReviewDto> CreateAsync(int customerId, CreateProductReviewDto dto)
    {
        if (await _unitOfWork.ProductReviews.HasCustomerReviewedAsync(customerId, dto.ProductId))
            throw new BadRequestException("You have already reviewed this product");

        var review = new Core.Entities.ProductReview
        {
            ProductId = dto.ProductId,
            CustomerId = customerId,
            Rating = dto.Rating,
            Title = dto.Title,
            Comment = dto.Comment,
            Pros = dto.Pros,
            Cons = dto.Cons,
            CreatedAt = DateTime.UtcNow
        };

        await _unitOfWork.ProductReviews.AddAsync(review);
        await _unitOfWork.SaveChangesAsync();
        return MapToDto(review);
    }

    public async Task<bool> ApproveAsync(int reviewId)
    {
        var review = await _unitOfWork.ProductReviews.GetByIdAsync(reviewId);
        if (review == null) return false;

        review.IsApproved = true;
        _unitOfWork.ProductReviews.Update(review);
        await _unitOfWork.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int reviewId)
    {
        var review = await _unitOfWork.ProductReviews.GetByIdAsync(reviewId);
        if (review == null) return false;

        _unitOfWork.ProductReviews.Remove(review);
        await _unitOfWork.SaveChangesAsync();
        return true;
    }

    public async Task<ProductReviewDto> AddSellerResponseAsync(int reviewId, string response)
    {
        var review = await _unitOfWork.ProductReviews.GetByIdAsync(reviewId);
        if (review == null) throw new NotFoundException("Review not found");

        review.SellerResponse = response;
        review.SellerResponseDate = DateTime.UtcNow;
        _unitOfWork.ProductReviews.Update(review);
        await _unitOfWork.SaveChangesAsync();
        return MapToDto(review);
    }

    private static ProductReviewDto MapToDto(Core.Entities.ProductReview r) => new()
    {
        Id = r.Id,
        ProductId = r.ProductId,
        CustomerId = r.CustomerId,
        CustomerName = r.Customer?.UserName ?? string.Empty,
        Rating = r.Rating,
        Title = r.Title,
        Comment = r.Comment,
        Pros = r.Pros,
        Cons = r.Cons,
        IsVerified = r.IsVerified,
        IsApproved = r.IsApproved,
        SellerResponse = r.SellerResponse,
        SellerResponseDate = r.SellerResponseDate,
        CreatedAt = r.CreatedAt
    };
}
