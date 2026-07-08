using KVINT.Core.Enums;

namespace KVINT.Core.Entities;

public class SupportTicket
{
    public int Id { get; set; }
    public string TicketNumber { get; set; }      // Уникальный номер тикета
    
    public int CustomerId { get; set; }
    public virtual Customer Customer { get; set; }
    
    public string Subject { get; set; }           // Тема обращения
    public string Message { get; set; }           // Первое сообщение
    
    public int? AssignedToAdminId { get; set; }   // Кто из админов обрабатывает
    
    public TicketStatus Status { get; set; } = TicketStatus.Open;
    public TicketPriority Priority { get; set; } = TicketPriority.Medium;
    public TicketCategory Category { get; set; }  // Order, Payment, Product, Other
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public DateTime? ClosedAt { get; set; }
    
    // Оценка качества
    public int? SatisfactionRating { get; set; }  // 1-5
    public string? SatisfactionComment { get; set; }
    
    // Navigation
    public virtual ICollection<SupportMessage> Messages { get; set; }
}