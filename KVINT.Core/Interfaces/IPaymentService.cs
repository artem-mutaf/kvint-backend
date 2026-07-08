using KVINT.Core.DTOs.Payment;

namespace KVINT.Services.Auth;

public interface IPaymentService
{
    Task<PaymentDto> ProcessPaymentAsync(int orderId, int paymentMethodId);
    Task<PaymentDto?> GetByOrderIdAsync(int orderId);
}