using System.Security.Claims;
using KVINT.Core.DTOs.Address;
using KVINT.Services.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KVINT.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class CustomerAddressController : ControllerBase
{
    private readonly ICustomerAddressService _addressService;

    public CustomerAddressController(ICustomerAddressService addressService)
    {
        _addressService = addressService;
    }

    private int GetCustomerId() =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    // GET: api/customeraddress
    [HttpGet]
    public async Task<ActionResult<IEnumerable<CustomerAddressDto>>> GetAll()
    {
        var addresses = await _addressService.GetByCustomerIdAsync(GetCustomerId());
        return Ok(addresses);
    }

    // GET: api/customeraddress/5
    [HttpGet("{id}")]
    public async Task<ActionResult<CustomerAddressDto>> GetById(int id)
    {
        var address = await _addressService.GetByIdAsync(id);
        return address != null ? Ok(address) : NotFound();
    }

    // POST: api/customeraddress
    [HttpPost]
    public async Task<ActionResult<CustomerAddressDto>> Create([FromBody] CreateCustomerAddressDto dto)
    {
        var created = await _addressService.CreateAsync(GetCustomerId(), dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    // PUT: api/customeraddress/5
    [HttpPut("{id}")]
    public async Task<ActionResult<CustomerAddressDto>> Update(int id, [FromBody] CreateCustomerAddressDto dto)
    {
        var updated = await _addressService.UpdateAsync(id, dto);
        return Ok(updated);
    }

    // DELETE: api/customeraddress/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var success = await _addressService.DeleteAsync(id);
        return success ? NoContent() : NotFound();
    }

    // PATCH: api/customeraddress/5/set-default
    [HttpPatch("{id}/set-default")]
    public async Task<IActionResult> SetDefault(int id)
    {
        var success = await _addressService.SetDefaultAsync(GetCustomerId(), id);
        return success ? Ok(new { success = true }) : NotFound();
    }
}
