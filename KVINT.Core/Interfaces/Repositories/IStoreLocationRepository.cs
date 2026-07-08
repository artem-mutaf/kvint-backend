using KVINT.Core.Entities;

namespace KVINT.Services.Auth.Repositories;

public interface IStoreLocationRepository : IGenericRepository<StoreLocation>
{
    Task<IEnumerable<StoreLocation>> GetActiveAsync();
}
