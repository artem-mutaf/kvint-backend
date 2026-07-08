using KVINT.Core.DTOs.PaymentMethod;
using KVINT.Services.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KVINT.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class PaymentMethodController : ControllerBase
{
    private readonly IPaymentMethodService _paymentMethodService;

    public PaymentMethodController(IPaymentMethodService paymentMethodService)
    {
        _paymentMethodService = paymentMethodService;
    }

    // GET: api/paymentmethod
    [HttpGet]
    public async Task<ActionResult<IEnumerable<PaymentMethodDto>>> GetAll([FromQuery] bool activeOnly = true)
    {
        var methods = await _paymentMethodService.GetAllAsync(activeOnly);
        return Ok(methods);
    }

    // GET: api/paymentmethod/5
    [HttpGet("{id}")]
    public async Task<ActionResult<PaymentMethodDto>> GetById(int id)
    {
        var method = await _paymentMethodService.GetByIdAsync(id);
        return method != null ? Ok(method) : NotFound();
    }

    // POST: api/paymentmethod
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<PaymentMethodDto>> Create([FromBody] CreatePaymentMethodDto dto)
    {
        var created = await _paymentMethodService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    // PUT: api/paymentmethod/5
    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<PaymentMethodDto>> Update(int id, [FromBody] CreatePaymentMethodDto dto)
    {
        var updated = await _paymentMethodService.UpdateAsync(id, dto);
        return Ok(updated);
    }

    // DELETE: api/paymentmethod/5
    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var success = await _paymentMethodService.DeleteAsync(id);
        return success ? NoContent() : NotFound();
    }

    // PATCH: api/paymentmethod/5/toggle
    [HttpPatch("{id}/toggle")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> ToggleActive(int id)
    {
        var success = await _paymentMethodService.ToggleActiveAsync(id);
        return success ? Ok(new { success = true }) : NotFound();
    }
}
