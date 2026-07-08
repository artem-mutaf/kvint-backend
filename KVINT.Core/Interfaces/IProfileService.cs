using KVINT.Core.DTOs.Profile;

namespace KVINT.Services.Auth;

public interface IProfileService
{
    Task<ProfileDto> GetByIdAsync(int customerId);
    Task<ProfileDto> UpdateAsync(int customerId, UpdateProfileDto dto);
    Task<bool> ChangePasswordAsync(int customerId, string currentPassword, string newPassword);
}
