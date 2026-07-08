using KVINT.Core.Entities;
using KVINT.Infrasctructure.Data;
using KVINT.Services.Auth.Repositories;
using Microsoft.EntityFrameworkCore;

namespace KVINT.Infrasctructure.Repositories;

public class CustomerAddressRepository : GenericRepository<CustomerAddress>, ICustomerAddressRepository
{
    public CustomerAddressRepository(ApplicationDbContext context) : base(context) { }

    public async Task<IEnumerable<CustomerAddress>> GetByCustomerIdAsync(int customerId)
    {
        return await _dbSet
            .Where(a => a.CustomerId == customerId && a.IsActive)
            .OrderByDescending(a => a.IsDefault)
            .ThenByDescending(a => a.CreatedAt)
            .ToListAsync();
    }

    public async Task<CustomerAddress?> GetDefaultAsync(int customerId)
    {
        return await _dbSet
            .FirstOrDefaultAsync(a => a.CustomerId == customerId && a.IsDefault && a.IsActive);
    }
}
