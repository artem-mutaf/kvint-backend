using KVINT.Core.DTOs.Profile;
using KVINT.Core.Entities;
using KVINT.Core.Exceptions;
using Microsoft.AspNetCore.Identity;

namespace KVINT.Services.Auth;

public class ProfileService : IProfileService
{
    private readonly UserManager<Customer> _userManager;

    public ProfileService(UserManager<Customer> userManager)
    {
        _userManager = userManager;
    }

    public async Task<ProfileDto> GetByIdAsync(int customerId)
    {
        var user = await _userManager.FindByIdAsync(customerId.ToString());
        if (user == null) throw new NotFoundException("User not found");
        return MapToDto(user);
    }

    public async Task<ProfileDto> UpdateAsync(int customerId, UpdateProfileDto dto)
    {
        var user = await _userManager.FindByIdAsync(customerId.ToString());
        if (user == null) throw new NotFoundException("User not found");

        user.FirstName = dto.FirstName;
        user.LastName = dto.LastName;
        user.Patronymic = dto.Patronymic;
        user.PhoneNumber = dto.PhoneNumber;
        user.BirthDate = dto.BirthDate;
        user.AvatarUrl = dto.AvatarUrl;
        user.IsSubscribedToNewsletter = dto.IsSubscribedToNewsletter;

        var result = await _userManager.UpdateAsync(user);
        if (!result.Succeeded)
            throw new BadRequestException(string.Join(", ", result.Errors.Select(e => e.Description)));

        return MapToDto(user);
    }

    public async Task<bool> ChangePasswordAsync(int customerId, string currentPassword, string newPassword)
    {
        var user = await _userManager.FindByIdAsync(customerId.ToString());
        if (user == null) throw new NotFoundException("User not found");

        var result = await _userManager.ChangePasswordAsync(user, currentPassword, newPassword);
        if (!result.Succeeded)
            throw new BadRequestException(string.Join(", ", result.Errors.Select(e => e.Description)));

        return true;
    }

    private static ProfileDto MapToDto(Customer u) => new()
    {
        Id = u.Id,
        Email = u.Email ?? string.Empty,
        FirstName = u.FirstName,
        LastName = u.LastName,
        Patronymic = u.Patronymic,
        PhoneNumber = u.PhoneNumber,
        BirthDate = u.BirthDate,
        AvatarUrl = u.AvatarUrl,
        IsSubscribedToNewsletter = u.IsSubscribedToNewsletter,
        RegistrationDate = u.RegistrationDate
    };
}
