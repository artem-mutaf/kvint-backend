using KVINT.Core.Entities;
using KVINT.Core.Enums;

namespace KVINT.Services.Auth.Repositories;

public interface ISupportTicketRepository : IGenericRepository<SupportTicket>
{
    Task<IEnumerable<SupportTicket>> GetByCustomerIdAsync(int customerId);
    Task<IEnumerable<SupportTicket>> GetByStatusAsync(TicketStatus status);
    Task<SupportTicket?> GetWithMessagesAsync(int ticketId);
}
