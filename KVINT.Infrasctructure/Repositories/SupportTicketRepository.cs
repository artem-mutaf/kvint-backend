using KVINT.Core.Entities;
using KVINT.Core.Enums;
using KVINT.Infrasctructure.Data;
using KVINT.Services.Auth.Repositories;
using Microsoft.EntityFrameworkCore;

namespace KVINT.Infrasctructure.Repositories;

public class SupportTicketRepository : GenericRepository<SupportTicket>, ISupportTicketRepository
{
    public SupportTicketRepository(ApplicationDbContext context) : base(context) { }

    public async Task<IEnumerable<SupportTicket>> GetByCustomerIdAsync(int customerId)
    {
        return await _dbSet
            .Where(t => t.CustomerId == customerId)
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<SupportTicket>> GetByStatusAsync(TicketStatus status)
    {
        return await _dbSet
            .Where(t => t.Status == status)
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync();
    }

    public async Task<SupportTicket?> GetWithMessagesAsync(int ticketId)
    {
        return await _dbSet
            .Include(t => t.Messages)
            .FirstOrDefaultAsync(t => t.Id == ticketId);
    }
}
