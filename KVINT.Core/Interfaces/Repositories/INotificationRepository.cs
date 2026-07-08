using KVINT.Core.Entities;

namespace KVINT.Services.Auth.Repositories;

public interface INotificationRepository : IGenericRepository<Notification>
{
    Task<IEnumerable<Notification>> GetByCustomerIdAsync(int customerId);
    Task<int> GetUnreadCountAsync(int customerId);
    Task MarkAllAsReadAsync(int customerId);
}
