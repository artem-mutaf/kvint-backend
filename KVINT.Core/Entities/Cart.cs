using KVINT.Core.Enums;

namespace KVINT.Core.Entities;

public class Cart
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public virtual Customer Customer { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    
    // Статус корзины (активна или уже оформлен заказ)
    public CartStatus Status { get; set; } = CartStatus.Active;  // Active, ConvertedToOrder, Abandoned
    
    // Navigation
    public virtual ICollection<CartItem> Items { get; set; }
}