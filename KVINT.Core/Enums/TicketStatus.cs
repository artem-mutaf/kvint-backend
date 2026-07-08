namespace KVINT.Core.Enums;

public enum TicketStatus
{
    Open = 1,        // Открыт
    InProgress = 2,  // В обработке
    WaitingCustomer = 3, // Ждем ответа от клиента
    Resolved = 4,    // Решен
    Closed = 5       // Закрыт
}