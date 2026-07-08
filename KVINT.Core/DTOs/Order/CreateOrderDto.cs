namespace KVINT.Core.DTOs.Order;

public class CreateOrderDto
{
    public int? CustomerAddressId { get; set; }     // Адрес доставки (null если самовывоз)
    public int? PickupLocationId { get; set; }      // Точка самовывоза (null если доставка)
    public string? CustomerNotes { get; set; }
    public int PaymentMethodId { get; set; }
}