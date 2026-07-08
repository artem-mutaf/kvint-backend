using KVINT.Core.Entities;

namespace KVINT.Services.Auth.Repositories;

public interface ISupportMessageRepository : IGenericRepository<SupportMessage>
{
    Task<IEnumerable<SupportMessage>> GetByTicketIdAsync(int ticketId);
}
