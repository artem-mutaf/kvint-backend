using KVINT.Core.Entities;

namespace KVINT.Services.Auth;

public interface IJwtTokenService
{
    Task<string> GenerateTokenAsync(Customer customer);
}