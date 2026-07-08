using KVINT.Core.DTOs.Auth;
using KVINT.Core.Entities;
using KVINT.Core.Exceptions;
using Microsoft.AspNetCore.Identity;

namespace KVINT.Services.Auth;

public class AuthService : IAuthService
{
    private readonly UserManager<Customer> _userManager;
    private readonly SignInManager<Customer> _signInManager;
    private readonly IJwtTokenService _jwtTokenService;   // создадим ниже

    public AuthService(UserManager<Customer> userManager, 
                       SignInManager<Customer> signInManager,
                       IJwtTokenService jwtTokenService)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _jwtTokenService = jwtTokenService;
    }

    public async Task<AuthResponseDto> RegisterAsync(RegisterDto dto)
    {
        if (dto.DateOfBirth.HasValue)
        {
            var today = DateTime.UtcNow;
            var dob = dto.DateOfBirth.Value;
            var age = today.Year - dob.Year;
            if (today < dob.AddYears(age)) age--;
            if (age < 18)
                throw new BadRequestException("Регистрация разрешена только лицам от 18 лет");
        }

        var customer = new Customer
        {
            UserName = dto.Email,
            Email = dto.Email,
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Patronymic = dto.Patronymic,
            PhoneNumber = dto.PhoneNumber,
            BirthDate = dto.DateOfBirth,
            RegistrationDate = DateTime.UtcNow
        };

        var result = await _userManager.CreateAsync(customer, dto.Password);

        if (!result.Succeeded)
            throw new BadRequestException(string.Join(", ", result.Errors.Select(e => e.Description)));

        // Назначаем роль по умолчанию
        await _userManager.AddToRoleAsync(customer, "Customer");

        var token = await _jwtTokenService.GenerateTokenAsync(customer);

        return new AuthResponseDto
        {
            Token = token,
            Expiration = DateTime.UtcNow.AddMinutes(1440),
            FirstName = customer.FirstName,
            LastName = customer.LastName,
            Roles = new List<string> { "Customer" }
        };
    }

    public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
    {
        var user = await _userManager.FindByEmailAsync(dto.Email);
        if (user == null)
            throw new UnauthorizedException("Invalid email or password");

        var result = await _signInManager.CheckPasswordSignInAsync(user, dto.Password, false);
        if (!result.Succeeded)
            throw new UnauthorizedException("Invalid email or password");

        var token = await _jwtTokenService.GenerateTokenAsync(user);

        return new AuthResponseDto
        {
            Token = token,
            Expiration = DateTime.UtcNow.AddMinutes(1440),
            FirstName = user.FirstName,
            LastName = user.LastName,
            Roles = (await _userManager.GetRolesAsync(user)).ToList()
        };
    }
    
    public async Task<AuthResponseDto> GetCurrentUserAsync(int userId)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user == null) 
            throw new NotFoundException("User not found");

        var roles = await _userManager.GetRolesAsync(user);

        return new AuthResponseDto
        {
            Token = "", // токен не возвращаем здесь
            Expiration = DateTime.UtcNow,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Roles = roles.ToList()
        };
    }
}