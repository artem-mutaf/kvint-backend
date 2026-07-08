namespace KVINT.Core.DTOs.Product;

public class ProductCreateDto
{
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
    public int StockQuantity { get; set; } = 0;
    
    public int CategoryId { get; set; }
    public string? KvintSeries { get; set; }
    public string? MainImageUrl { get; set; }
    
    public bool IsNew { get; set; } = false;
    public bool IsRecommended { get; set; } = false;
}