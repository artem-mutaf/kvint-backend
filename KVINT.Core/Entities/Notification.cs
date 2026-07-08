using KVINT.Core.Enums;

namespace KVINT.Core.Entities;

public class Notification
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public virtual Customer Customer { get; set; }
    
    public string Title { get; set; }
    public string Message { get; set; }
    public string? Body { get; set; }             // Полный текст
    
    // Тип уведомления
    public NotificationType Type { get; set; }    // Order, Promo, System, Support
    
    // Ссылка на связанный объект (для клика)
    public string? Link { get; set; }             // /orders/123
    public int? RelatedEntityId { get; set; }     // ID заказа, тикета и т.д.
    public string? RelatedEntityType { get; set; } // "Order", "SupportTicket"
    
    // Статус
    public bool IsRead { get; set; }
    public DateTime? ReadAt { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    // Для массовых рассылок
    public int? CampaignId { get; set; }
}