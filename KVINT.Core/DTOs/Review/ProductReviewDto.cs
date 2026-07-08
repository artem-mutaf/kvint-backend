namespace KVINT.Core.DTOs.Review;

public class ProductReviewDto
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public int Rating { get; set; }
    public string? Title { get; set; }
    public string Comment { get; set; } = string.Empty;
    public string? Pros { get; set; }
    public string? Cons { get; set; }
    public bool IsVerified { get; set; }
    public bool IsApproved { get; set; }
    public string? SellerResponse { get; set; }
    public DateTime? SellerResponseDate { get; set; }
    public DateTime CreatedAt { get; set; }
}
