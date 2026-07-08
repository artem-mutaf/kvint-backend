namespace KVINT.Core.DTOs.Product;

public class ProductImageDto
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public string? AltText { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsMain { get; set; }
    public long? FileSize { get; set; }
    public string? FileName { get; set; }
}