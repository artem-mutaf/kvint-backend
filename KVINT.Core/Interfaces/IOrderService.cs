using KVINT.Core.DTOs.Order;
using KVINT.Core.Enums;

namespace KVINT.Services.Auth;

public interface IOrderService
{
    Task<OrderDto> CreateOrderFromCartAsync(int customerId, CreateOrderDto dto);
    Task<OrderDto?> GetByIdAsync(int orderId, int customerId);
    Task<IEnumerable<OrderDto>> GetMyOrdersAsync(int customerId);
    Task<IEnumerable<OrderDto>> GetAllOrdersAsync(); // для админа
    Task UpdateOrderStatusAsync(int orderId, OrderStatus status);
    Task UpdatePaymentStatusAsync(int orderId, PaymentStatus status);
}