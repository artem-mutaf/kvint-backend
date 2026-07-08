using KVINT.Core.Enums;

namespace KVINT.Core.Entities;

public class Order
{
    public int Id { get; set; }
    public string OrderNumber { get; set; }       // уникальный номер, например KV-20241201-0001
    
    public int CustomerId { get; set; }
    public virtual Customer Customer { get; set; }
    
    public DateTime OrderDate { get; set; } = DateTime.UtcNow;
    public DateTime? PaidDate { get; set; }
    public DateTime? ShippedDate { get; set; }
    public DateTime? DeliveredDate { get; set; }
    
    // Адрес доставки (null если самовывоз)
    public int? CustomerAddressId { get; set; }
    public virtual CustomerAddress ShippingAddress { get; set; }

    // Самовывоз (null если доставка)
    public int? PickupLocationId { get; set; }
    public virtual StoreLocation? PickupLocation { get; set; }
    
    // Способ оплаты
    public int PaymentMethodId { get; set; }
    public virtual PaymentMethod PaymentMethod { get; set; }
    
    // Финансы
    public decimal Subtotal { get; set; }         // Сумма без доставки
    public decimal ShippingCost { get; set; }     // Стоимость доставки
    public decimal DiscountAmount { get; set; }   // Скидка
    public decimal TotalAmount { get; set; }      // Итого
    
    // Статусы
    public OrderStatus OrderStatus { get; set; } = OrderStatus.Pending;
    public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Pending;
    
    // Дополнительно
    public string? CustomerNotes { get; set; }    // Комментарий к заказу
    public string? AdminNotes { get; set; }       // Внутренние заметки
    public string? TrackingNumber { get; set; }   // Трек-номер доставки
    public string? DeliveryCompany { get; set; }  // Компания доставки
    
    // Navigation
    public virtual ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
    public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();
}