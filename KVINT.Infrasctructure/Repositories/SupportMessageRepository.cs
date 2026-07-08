using KVINT.Core.Entities;
using KVINT.Infrasctructure.Data;
using KVINT.Services.Auth.Repositories;
using Microsoft.EntityFrameworkCore;

namespace KVINT.Infrasctructure.Repositories;

public class SupportMessageRepository : GenericRepository<SupportMessage>, ISupportMessageRepository
{
    public SupportMessageRepository(ApplicationDbContext context) : base(context) { }

    public async Task<IEnumerable<SupportMessage>> GetByTicketIdAsync(int ticketId)
    {
        return await _dbSet
            .Where(m => m.TicketId == ticketId)
            .OrderBy(m => m.SentAt)
            .ToListAsync();
    }
}
