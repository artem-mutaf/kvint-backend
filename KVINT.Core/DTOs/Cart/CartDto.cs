using KVINT.Core.Enums;

namespace KVINT.Core.DTOs.CartItem;

public class CartDto
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public CartStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public List<CartItemDto> Items { get; set; } = new();
    public decimal TotalAmount => Items.Sum(i => i.TotalPrice);
}