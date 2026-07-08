using KVINT.Core.DTOs.Address;

namespace KVINT.Core.DTOs.Order;

public class OrderDto
{
    public int Id { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public int CustomerId { get; set; }
    public DateTime OrderDate { get; set; }
    public decimal TotalAmount { get; set; }
    public string Status { get; set; } = string.Empty;
    public string PaymentStatus { get; set; } = string.Empty;
    public List<OrderItemDto> Items { get; set; } = new();
    public CustomerAddressDto? ShippingAddress { get; set; }
    public PickupLocationInfo? PickupLocation { get; set; }
}

public class PickupLocationInfo
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string? WorkingHours { get; set; }
    public string? PhoneNumber { get; set; }
}