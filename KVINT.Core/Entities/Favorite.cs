namespace KVINT.Core.Entities;

public class Favorite
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public virtual Customer Customer { get; set; }
    
    public string? Name { get; set; }             // "Мои любимые вина" (для плейлистов)
    public bool IsDefault { get; set; } = false;  // Избранное по умолчанию
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    // Navigation
    public virtual ICollection<FavoriteItem> Items { get; set; }
}