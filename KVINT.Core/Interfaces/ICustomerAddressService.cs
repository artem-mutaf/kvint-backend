using KVINT.Core.DTOs.Address;

namespace KVINT.Services.Auth;

public interface ICustomerAddressService
{
    Task<IEnumerable<CustomerAddressDto>> GetByCustomerIdAsync(int customerId);
    Task<CustomerAddressDto?> GetByIdAsync(int id);
    Task<CustomerAddressDto> CreateAsync(int customerId, CreateCustomerAddressDto dto);
    Task<CustomerAddressDto> UpdateAsync(int id, CreateCustomerAddressDto dto);
    Task<bool> DeleteAsync(int id);
    Task<bool> SetDefaultAsync(int customerId, int addressId);
}
