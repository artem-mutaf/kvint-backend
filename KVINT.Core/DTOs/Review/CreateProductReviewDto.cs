namespace KVINT.Core.DTOs.Review;

public class CreateProductReviewDto
{
    public int ProductId { get; set; }
    public int Rating { get; set; }
    public string? Title { get; set; }
    public string Comment { get; set; } = string.Empty;
    public string? Pros { get; set; }
    public string? Cons { get; set; }
}
