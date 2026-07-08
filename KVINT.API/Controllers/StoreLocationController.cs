using KVINT.Core.DTOs.StoreLocation;
using KVINT.Services.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KVINT.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class StoreLocationController : ControllerBase
{
    private readonly IStoreLocationService _storeLocationService;

    public StoreLocationController(IStoreLocationService storeLocationService)
    {
        _storeLocationService = storeLocationService;
    }

    // GET: api/storelocation
    [HttpGet]
    public async Task<ActionResult<IEnumerable<StoreLocationDto>>> GetAll([FromQuery] bool activeOnly = true)
    {
        var locations = await _storeLocationService.GetAllAsync(activeOnly);
        return Ok(locations);
    }

    // GET: api/storelocation/5
    [HttpGet("{id}")]
    public async Task<ActionResult<StoreLocationDto>> GetById(int id)
    {
        var location = await _storeLocationService.GetByIdAsync(id);
        return location != null ? Ok(location) : NotFound();
    }

    // POST: api/storelocation
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<StoreLocationDto>> Create([FromBody] CreateStoreLocationDto dto)
    {
        var created = await _storeLocationService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    // PUT: api/storelocation/5
    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<StoreLocationDto>> Update(int id, [FromBody] CreateStoreLocationDto dto)
    {
        var updated = await _storeLocationService.UpdateAsync(id, dto);
        return Ok(updated);
    }

    // DELETE: api/storelocation/5
    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var success = await _storeLocationService.DeleteAsync(id);
        return success ? NoContent() : NotFound();
    }

    // PATCH: api/storelocation/5/toggle
    [HttpPatch("{id}/toggle")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> ToggleActive(int id)
    {
        var success = await _storeLocationService.ToggleActiveAsync(id);
        return success ? Ok(new { success = true }) : NotFound();
    }
}
