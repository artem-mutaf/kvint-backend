using KVINT.Core.Entities;

namespace KVINT.Services.Auth.Repositories;

public interface ICustomerAddressRepository : IGenericRepository<CustomerAddress>
{
    Task<IEnumerable<CustomerAddress>> GetByCustomerIdAsync(int customerId);
    Task<CustomerAddress?> GetDefaultAsync(int customerId);
}