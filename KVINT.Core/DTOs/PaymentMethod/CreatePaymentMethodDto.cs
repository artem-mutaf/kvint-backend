namespace KVINT.Core.DTOs.PaymentMethod;

public class CreatePaymentMethodDto
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? LogoUrl { get; set; }
    public int DisplayOrder { get; set; }
}
