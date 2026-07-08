using KVINT.Core.DTOs.Address;
using KVINT.Core.DTOs.Order;
using KVINT.Core.Entities;
using KVINT.Core.Enums;
using KVINT.Core.Exceptions;
using KVINT.Services.Auth;

namespace KVINT.Services.Order;

public class OrderService : IOrderService
{
    private readonly IUnitOfWork _unitOfWork;

    public OrderService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<OrderDto> CreateOrderFromCartAsync(int customerId, CreateOrderDto dto)
    {
        // 1. Получаем активную корзину
        var cart = await _unitOfWork.Carts.GetActiveCartByCustomerIdAsync(customerId);
        if (cart == null || !cart.Items.Any())
            throw new BadRequestException("Cart is empty");

        // 2. Проверяем адрес доставки или точку самовывоза
        if (dto.CustomerAddressId.HasValue && dto.PickupLocationId.HasValue)
            throw new BadRequestException("Specify either delivery address or pickup location, not both");

        CustomerAddress? address = null;
        if (dto.CustomerAddressId.HasValue)
        {
            address = await _unitOfWork.CustomerAddresses.GetByIdAsync(dto.CustomerAddressId.Value);
            if (address == null || address.CustomerId != customerId)
                throw new BadRequestException("Invalid address");
        }

        if (dto.PickupLocationId.HasValue)
        {
            var location = await _unitOfWork.StoreLocations.GetByIdAsync(dto.PickupLocationId.Value);
            if (location == null || !location.IsActive)
                throw new BadRequestException("Invalid pickup location");
        }

        // 3. Создаём заказ
        var orderNumber = $"KV-{DateTime.UtcNow:yyyyMMdd}-{new Random().Next(1000, 9999)}";

        var order = new Core.Entities.Order
        {
            OrderNumber = orderNumber,
            CustomerId = customerId,
            CustomerAddressId = dto.CustomerAddressId,
            PickupLocationId = dto.PickupLocationId,
            PaymentMethodId = dto.PaymentMethodId,
            OrderStatus = dto.PickupLocationId.HasValue ? OrderStatus.Processing : OrderStatus.Pending,
            PaymentStatus = PaymentStatus.Pending,
            CustomerNotes = dto.CustomerNotes,
            OrderDate = DateTime.UtcNow
        };

        decimal subtotal = 0;

        foreach (var cartItem in cart.Items)
        {
            var orderItem = new OrderItem
            {
                ProductId = cartItem.ProductId,
                ProductName = cartItem.Product?.Name ?? "Unknown Product",
                UnitPrice = cartItem.UnitPrice,
                Quantity = cartItem.Quantity,
                TotalPrice = cartItem.UnitPrice * cartItem.Quantity
            };

            order.Items.Add(orderItem);
            subtotal += orderItem.TotalPrice;
        }

        order.Subtotal = subtotal;
        order.ShippingCost = 0;           // пока фиксируем 0, позже можно добавить логику
        order.TotalAmount = subtotal;

        await _unitOfWork.Orders.AddAsync(order);

        // 4. Очищаем корзину
        await _unitOfWork.Carts.ClearCartItemsAsync(cart.Id);

        await _unitOfWork.SaveChangesAsync();

        // Перезагружаем из БД, чтобы навигационные свойства (PickupLocation и т.д.) были заполнены
        var saved = await _unitOfWork.Orders.GetByIdWithItemsAsync(order.Id);
        return await MapToDto(saved!);
    }

    public async Task<OrderDto?> GetByIdAsync(int orderId, int customerId)
    {
        var order = await _unitOfWork.Orders.GetByIdWithItemsAsync(orderId);
        if (order == null || order.CustomerId != customerId)
            return null;

        return await MapToDto(order);
    }

    public async Task<IEnumerable<OrderDto>> GetMyOrdersAsync(int customerId)
    {
        var orders = await _unitOfWork.Orders.GetOrdersByCustomerIdAsync(customerId);
        var dtos = new List<OrderDto>();

        foreach (var order in orders)
        {
            dtos.Add(await MapToDto(order));
        }

        return dtos;
    }

    public async Task<IEnumerable<OrderDto>> GetAllOrdersAsync()
    {
        var orders = await _unitOfWork.Orders.GetAllWithItemsAsync();
        var dtos = new List<OrderDto>();

        foreach (var order in orders)
        {
            dtos.Add(await MapToDto(order));
        }

        return dtos;
    }

    public async Task UpdateOrderStatusAsync(int orderId, OrderStatus status)
    {
        var order = await _unitOfWork.Orders.GetByIdAsync(orderId);
        if (order == null) throw new NotFoundException("Order not found");

        order.OrderStatus = status;

        _unitOfWork.Orders.Update(order);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task UpdatePaymentStatusAsync(int orderId, PaymentStatus status)
    {
        var order = await _unitOfWork.Orders.GetByIdAsync(orderId);
        if (order == null) throw new NotFoundException("Order not found");

        order.PaymentStatus = status;
        if (status == PaymentStatus.Paid)
            order.PaidDate = DateTime.UtcNow;

        _unitOfWork.Orders.Update(order);
        await _unitOfWork.SaveChangesAsync();
    }

    private async Task<OrderDto> MapToDto(Core.Entities.Order order)
    {
        return new OrderDto
        {
            Id = order.Id,
            OrderNumber = order.OrderNumber,
            CustomerId = order.CustomerId,
            OrderDate = order.OrderDate,
            TotalAmount = order.TotalAmount,
            Status = order.OrderStatus.ToString(),
            PaymentStatus = order.PaymentStatus.ToString(),
            Items = order.Items.Select(i => new OrderItemDto
            {
                ProductId = i.ProductId,
                ProductName = i.ProductName,
                UnitPrice = i.UnitPrice,
                Quantity = i.Quantity,
                TotalPrice = i.TotalPrice
            }).ToList(),
            ShippingAddress = order.ShippingAddress != null ? new CustomerAddressDto
            {
                Id = order.ShippingAddress.Id,
                RecipientName = order.ShippingAddress.RecipientName,
                PhoneNumber = order.ShippingAddress.PhoneNumber,
                Email = order.ShippingAddress.Email,
                Country = order.ShippingAddress.Country,
                City = order.ShippingAddress.City,
                Street = order.ShippingAddress.Street,
                Building = order.ShippingAddress.Building,
                Apartment = order.ShippingAddress.Apartment,
                PostalCode = order.ShippingAddress.PostalCode,
                Entrance = order.ShippingAddress.Entrance,
                Floor = order.ShippingAddress.Floor,
                IntercomCode = order.ShippingAddress.IntercomCode,
                DeliveryInstructions = order.ShippingAddress.DeliveryInstructions,
                IsDefault = order.ShippingAddress.IsDefault
            } : null,
            PickupLocation = order.PickupLocation != null ? new PickupLocationInfo
            {
                Id = order.PickupLocation.Id,
                Name = order.PickupLocation.Name,
                Address = order.PickupLocation.Address,
                City = order.PickupLocation.City,
                WorkingHours = order.PickupLocation.WorkingHours,
                PhoneNumber = order.PickupLocation.PhoneNumber
            } : null
        };
    }
}