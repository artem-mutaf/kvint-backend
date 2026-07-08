namespace KVINT.Core.Entities;

public class PaymentMethod
{
    public int Id { get; set; }
    public string Name { get; set; }              // "Card", "Cash", "Apple Pay"
    public string? Description { get; set; }
    public string? LogoUrl { get; set; }
    public bool IsActive { get; set; } = true;
    public int DisplayOrder { get; set; }
}