using KVINT.Core.Entities;

namespace KVINT.Services.Auth.Repositories;

public interface IPaymentMethodRepository : IGenericRepository<PaymentMethod>
{
    Task<IEnumerable<PaymentMethod>> GetActiveAsync();
}
