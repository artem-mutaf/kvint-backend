namespace KVINT.Core.DTOs.Product;

public class ProductVariantDto
{
    public int Id { get; set; }
    public string Volume { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public decimal Price { get; set; }
    public decimal? OldPrice { get; set; }
    public int StockQuantity { get; set; }
    public bool IsAvailable { get; set; }
    public int DisplayOrder { get; set; }
}

public class ProductVariantCreateDto
{
    public string Volume { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public decimal Price { get; set; }
    public decimal? OldPrice { get; set; }
    public int StockQuantity { get; set; } = 0;
    public bool IsAvailable { get; set; } = true;
    public int DisplayOrder { get; set; }
}
