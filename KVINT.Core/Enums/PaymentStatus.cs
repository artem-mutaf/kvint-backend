namespace KVINT.Core.Enums;

public enum PaymentStatus
{
    Pending = 1,        // Ожидает оплаты
    Paid = 2,           // Оплачен
    Failed = 3,         // Ошибка оплаты
    Refunded = 4        // Возвращен
}