using KVINT.Core.Entities;
using KVINT.Infrasctructure.Data;
using KVINT.Services.Auth.Repositories;
using Microsoft.EntityFrameworkCore;

namespace KVINT.Infrasctructure.Repositories;

public class PaymentMethodRepository : GenericRepository<PaymentMethod>, IPaymentMethodRepository
{
    public PaymentMethodRepository(ApplicationDbContext context) : base(context) { }

    public async Task<IEnumerable<PaymentMethod>> GetActiveAsync()
    {
        return await _dbSet
            .Where(p => p.IsActive)
            .OrderBy(p => p.DisplayOrder)
            .ToListAsync();
    }
}
