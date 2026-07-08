using KVINT.Core.Entities;

namespace KVINT.Services.Auth.Repositories;

public interface IFavoriteRepository : IGenericRepository<Favorite>
{
    Task<IEnumerable<Favorite>> GetByCustomerIdAsync(int customerId);
    Task<Favorite?> GetDefaultAsync(int customerId);
    Task<Favorite?> GetWithItemsAsync(int favoriteId);
    Task<Favorite?> GetDefaultWithItemsAsync(int customerId);
}