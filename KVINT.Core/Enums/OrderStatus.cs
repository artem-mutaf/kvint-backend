namespace KVINT.Core.Enums;

public enum OrderStatus
{
    Pending = 1,           // Ожидает обработки
    Processing = 2,        // Обрабатывается
    Shipped = 3,           // Отправлен (доставка)
    Delivered = 4,         // Доставлен / Выдан
    Cancelled = 5,         // Отменен
    Refunded = 6,          // Возврат
    ReadyForPickup = 7,    // Готов к выдаче (самовывоз)
}