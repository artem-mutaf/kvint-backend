namespace KVINT.Core.DTOs.Support;

public class CreateSupportMessageDto
{
    public string Message { get; set; } = string.Empty;
    public string? AttachmentUrl { get; set; }
}
