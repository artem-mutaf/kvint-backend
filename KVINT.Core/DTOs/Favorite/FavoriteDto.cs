namespace KVINT.Core.DTOs.Favorite;

public class FavoriteDto
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public string? Name { get; set; }
    public bool IsDefault { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<FavoriteItemDto> Items { get; set; } = new();
}
