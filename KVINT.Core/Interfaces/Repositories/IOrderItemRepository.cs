using KVINT.Core.Entities;

namespace KVINT.Services.Auth.Repositories;

public interface IOrderItemRepository : IGenericRepository<OrderItem>
{
    Task<IEnumerable<OrderItem>> GetByOrderIdAsync(int orderId);
}