namespace KVINT.Core.Entities;

public class StoreLocation
{
    public int Id { get; set; }
    public string Name { get; set; }              // "Квинт Тирасполь", "Квинт Бендеры"
    public string? Description { get; set; }
    
    // Адрес
    public string Address { get; set; }
    public string City { get; set; }
    public string? Country { get; set; } = "Moldova";
    
    // Контакты
    public string? PhoneNumber { get; set; }
    public string? Email { get; set; }
    public string? WorkingHours { get; set; }     // "Пн-Пт: 9:00-20:00, Сб: 10:00-18:00"
    
    // Координаты для карты
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }
    
    // Дополнительно
    public string? ImageUrl { get; set; }         // Фото магазина
    public bool HasParking { get; set; }
    public bool HasWheelchairAccess { get; set; }
    
    public bool IsActive { get; set; } = true;
    public int DisplayOrder { get; set; }
}