using KVINT.Core.DTOs.Payment;
using KVINT.Core.Enums;
using KVINT.Core.Exceptions;
using KVINT.Services.Auth;

namespace KVINT.Services.Payment;

public class PaymentService : IPaymentService
{
    private readonly IUnitOfWork _unitOfWork;

    public PaymentService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<PaymentDto> ProcessPaymentAsync(int orderId, int paymentMethodId)
    {
        var order = await _unitOfWork.Orders.GetByIdAsync(orderId);
        if (order == null) throw new NotFoundException("Order not found");

        var payment = new Core.Entities.Payment
        {
            OrderId = orderId,
            PaymentMethodId = paymentMethodId,
            Amount = order.TotalAmount,
            Status = PaymentStatus.Paid,
            TransactionId = $"TRX-{DateTime.UtcNow:yyyyMMddHHmmss}",
            CreatedAt = DateTime.UtcNow
        };

        await _unitOfWork.Payments.AddAsync(payment);

        // Обновляем статус заказа
        order.PaymentStatus = PaymentStatus.Paid;
        order.PaidDate = DateTime.UtcNow;
        order.OrderStatus = OrderStatus.Processing;

        _unitOfWork.Orders.Update(order);
        await _unitOfWork.SaveChangesAsync();

        return new PaymentDto
        {
            Id = payment.Id,
            OrderId = payment.OrderId,
            Amount = payment.Amount,
            Status = payment.Status.ToString(),
            TransactionId = payment.TransactionId,
            CreatedAt = payment.CreatedAt
        };
    }

    public async Task<PaymentDto?> GetByOrderIdAsync(int orderId)
    {
        var payment = await _unitOfWork.Payments.GetByOrderIdAsync(orderId);
        if (payment == null) return null;

        return new PaymentDto
        {
            Id = payment.Id,
            OrderId = payment.OrderId,
            Amount = payment.Amount,
            Status = payment.Status.ToString(),
            TransactionId = payment.TransactionId,
            CreatedAt = payment.CreatedAt
        };
    }
}