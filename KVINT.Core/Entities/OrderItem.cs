namespace KVINT.Core.Entities;

public class OrderItem
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public virtual Order Order { get; set; }
    
    public int ProductId { get; set; }
    public virtual Product Product { get; set; }
    
    public string ProductName { get; set; }       // Снэпшот названия на момент покупки
    public decimal UnitPrice { get; set; }        // Цена за единицу
    public int Quantity { get; set; }
    public decimal TotalPrice { get; set; }       // UnitPrice * Quantity
    
    public string? ProductImage { get; set; }     // Снэпшот фото
}