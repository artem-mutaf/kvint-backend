namespace KVINT.Core.DTOs.CartItem;

public class AddToCartDto
{
    public int ProductId { get; set; }
    public int? VariantId { get; set; }
    public int Quantity { get; set; } = 1;
}