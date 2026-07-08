using KVINT.Core.DTOs.Support;
using KVINT.Core.Enums;

namespace KVINT.Services.Auth;

public interface ISupportTicketService
{
    Task<IEnumerable<SupportTicketDto>> GetByCustomerIdAsync(int customerId);
    Task<IEnumerable<SupportTicketDto>> GetAllAsync(TicketStatus? status = null);
    Task<SupportTicketDto?> GetWithMessagesAsync(int ticketId);
    Task<SupportTicketDto> CreateAsync(int customerId, CreateSupportTicketDto dto);
    Task<SupportMessageDto> AddMessageAsync(int ticketId, int senderId, string senderRole, string senderName, CreateSupportMessageDto dto);
    Task<bool> CloseAsync(int ticketId, int? satisfactionRating = null, string? comment = null);
    Task<bool> UpdateStatusAsync(int ticketId, TicketStatus status);
}
