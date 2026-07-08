namespace KVINT.Core.Entities;

public class CartItem
{
    public int Id { get; set; }
    public int CartId { get; set; }
    public virtual Cart Cart { get; set; }
    
    public int ProductId { get; set; }
    public virtual Product Product { get; set; }

    public int? VariantId { get; set; }
    public string? Volume { get; set; }

    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    
    public DateTime AddedAt { get; set; } = DateTime.UtcNow;
}