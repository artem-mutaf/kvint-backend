using KVINT.Core.DTOs.Auth;

namespace KVINT.Services.Auth;

public interface IAuthService
{
    Task<AuthResponseDto> RegisterAsync(RegisterDto dto);
    Task<AuthResponseDto> LoginAsync(LoginDto dto);
    Task<AuthResponseDto> GetCurrentUserAsync(int userId);
}