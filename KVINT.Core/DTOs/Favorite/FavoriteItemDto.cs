namespace KVINT.Core.DTOs.Favorite;

public class FavoriteItemDto
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string? ProductImageUrl { get; set; }
    public decimal ProductPrice { get; set; }
    public string? Note { get; set; }
    public DateTime AddedAt { get; set; }
}
