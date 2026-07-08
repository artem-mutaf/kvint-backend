namespace KVINT.Core.DTOs.Product;

public class ProductDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Slug { get; set; }
    public string Description { get; set; } = string.Empty;
    public string? ShortDescription { get; set; }
    
    public string Type { get; set; } = string.Empty;
    public string? GrapeVariety { get; set; }
    public int? Year { get; set; }
    public decimal? AlcoholPercentage { get; set; }
    public string? Volume { get; set; }
    public string? Aging { get; set; }
    
    public decimal Price { get; set; }
    public decimal? OldPrice { get; set; }
    public int StockQuantity { get; set; }
    public bool IsInStock { get; set; }
    
    public int CategoryId { get; set; }
    public string? CategoryName { get; set; }
    
    public string? KvintSeries { get; set; }
    public string? MainImageUrl { get; set; }
    
    public bool IsActive { get; set; }
    public bool IsNew { get; set; }
    public bool IsRecommended { get; set; }
    
    public double AverageRating { get; set; }
    public int ReviewsCount { get; set; }
    public DateTime CreatedAt { get; set; }

    public List<ProductVariantDto> Variants { get; set; } = new();
}