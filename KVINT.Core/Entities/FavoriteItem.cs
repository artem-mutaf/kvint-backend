namespace KVINT.Core.Entities;

public class FavoriteItem
{
    public int Id { get; set; }
    public int FavoriteId { get; set; }
    public virtual Favorite Favorite { get; set; }
    
    public int ProductId { get; set; }
    public virtual Product Product { get; set; }
    
    public DateTime AddedAt { get; set; } = DateTime.UtcNow;
    public string? Note { get; set; }             // Заметка пользователя
}