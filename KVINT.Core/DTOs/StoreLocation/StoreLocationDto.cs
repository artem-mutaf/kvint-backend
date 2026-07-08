namespace KVINT.Core.DTOs.StoreLocation;

public class StoreLocationDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string? Country { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Email { get; set; }
    public string? WorkingHours { get; set; }
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }
    public string? ImageUrl { get; set; }
    public bool HasParking { get; set; }
    public bool HasWheelchairAccess { get; set; }
    public bool IsActive { get; set; }
    public int DisplayOrder { get; set; }
}
