using KVINT.Core.Enums;

namespace KVINT.Core.Entities;

public class Payment
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public virtual Order Order { get; set; }
    
    public int PaymentMethodId { get; set; }
    public virtual PaymentMethod PaymentMethod { get; set; }
    
    public decimal Amount { get; set; }
    public PaymentStatus Status { get; set; }
    
    public string? TransactionId { get; set; }    // ID транзакции от платежной системы
    public string? PaymentDetails { get; set; }   // JSON с деталями платежа
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? CompletedAt { get; set; }
}