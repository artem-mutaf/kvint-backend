using KVINT.Core.Enums;

namespace KVINT.Core.DTOs.Address;

public class CreateCustomerAddressDto
{
    public AddressType Type { get; set; } = AddressType.Shipping;
    public string RecipientName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string Country { get; set; } = "Moldova";
    public string City { get; set; } = string.Empty;
    public string Street { get; set; } = string.Empty;
    public string? Building { get; set; }
    public string? Apartment { get; set; }
    public string? PostalCode { get; set; }
    public string? Entrance { get; set; }
    public string? Floor { get; set; }
    public string? IntercomCode { get; set; }
    public string? DeliveryInstructions { get; set; }
    public bool IsDefault { get; set; }
}
