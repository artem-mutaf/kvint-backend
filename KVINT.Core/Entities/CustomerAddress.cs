using KVINT.Core.Enums;

namespace KVINT.Core.Entities;

public class CustomerAddress
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public virtual Customer Customer { get; set; }
    
    // Тип адреса
    public AddressType Type { get; set; } = AddressType.Shipping;  // Shipping, Billing, Both
    
    // Контактные данные получателя
    public string RecipientName { get; set; }     // ФИО получателя
    public string PhoneNumber { get; set; }
    public string? Email { get; set; }
    
    // Адрес
    public string Country { get; set; } = "Moldova";
    public string City { get; set; }
    public string Street { get; set; }
    public string? Building { get; set; }         // Дом
    public string? Apartment { get; set; }        // Квартира
    public string? PostalCode { get; set; }
    
    // Дополнительно
    public string? Entrance { get; set; }         // Подъезд
    public string? Floor { get; set; }            // Этаж
    public string? IntercomCode { get; set; }     // Код домофона
    public string? DeliveryInstructions { get; set; } // Инструкции для курьера
    
    // Координаты (для точной доставки)
    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }
    
    // Статус
    public bool IsDefault { get; set; }           // Адрес по умолчанию
    public bool IsActive { get; set; } = true;
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}