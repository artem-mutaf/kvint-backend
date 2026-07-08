using System.ComponentModel.DataAnnotations;

namespace KVINT.Core.DTOs.Profile;

public class UpdateProfileDto
{
    [Required, MaxLength(100)]
    public string FirstName { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string LastName { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? Patronymic { get; set; }

    [Phone]
    public string? PhoneNumber { get; set; }

    public DateTime? BirthDate { get; set; }
    public string? AvatarUrl { get; set; }
    public bool IsSubscribedToNewsletter { get; set; }
}
