using System.Security.Claims;
using KVINT.Core.DTOs.Profile;
using KVINT.Services.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KVINT.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class ProfileController : ControllerBase
{
    private readonly IProfileService _profileService;

    public ProfileController(IProfileService profileService)
    {
        _profileService = profileService;
    }

    private int GetCustomerId() =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    // GET: api/profile
    [HttpGet]
    public async Task<ActionResult<ProfileDto>> Get()
    {
        var profile = await _profileService.GetByIdAsync(GetCustomerId());
        return Ok(profile);
    }

    // PUT: api/profile
    [HttpPut]
    public async Task<ActionResult<ProfileDto>> Update([FromBody] UpdateProfileDto dto)
    {
        var profile = await _profileService.UpdateAsync(GetCustomerId(), dto);
        return Ok(profile);
    }

    // PATCH: api/profile/change-password
    [HttpPatch("change-password")]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest request)
    {
        await _profileService.ChangePasswordAsync(GetCustomerId(), request.CurrentPassword, request.NewPassword);
        return Ok(new { message = "Password changed successfully" });
    }
}

public class ChangePasswordRequest
{
    public string CurrentPassword { get; set; } = string.Empty;
    public string NewPassword { get; set; } = string.Empty;
}
