using KVINT.Core.DTOs.PaymentMethod;

namespace KVINT.Services.Auth;

public interface IPaymentMethodService
{
    Task<IEnumerable<PaymentMethodDto>> GetAllAsync(bool activeOnly = true);
    Task<PaymentMethodDto?> GetByIdAsync(int id);
    Task<PaymentMethodDto> CreateAsync(CreatePaymentMethodDto dto);
    Task<PaymentMethodDto> UpdateAsync(int id, CreatePaymentMethodDto dto);
    Task<bool> DeleteAsync(int id);
    Task<bool> ToggleActiveAsync(int id);
}
