using KVINT.Core.Enums;

namespace KVINT.Core.DTOs.Support;

public class CreateSupportTicketDto
{
    public string Subject { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public TicketCategory Category { get; set; }
    public TicketPriority Priority { get; set; } = TicketPriority.Medium;
}
