namespace KVINT.Core.Entities;

public class SupportMessage
{
    public int Id { get; set; }
    public int TicketId { get; set; }
    public virtual SupportTicket Ticket { get; set; }
    
    public int SenderId { get; set; }             // UserId (Customer или Admin)
    public string SenderRole { get; set; }        // "Customer" или "Admin"
    public string SenderName { get; set; }        // Имя отправителя
    
    public string Message { get; set; }
    public string? AttachmentUrl { get; set; }    // Вложения
    
    public bool IsRead { get; set; }
    public DateTime? ReadAt { get; set; }
    
    public DateTime SentAt { get; set; } = DateTime.UtcNow;
}