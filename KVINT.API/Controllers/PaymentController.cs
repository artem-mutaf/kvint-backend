using KVINT.Core.DTOs.Payment;
using KVINT.Services.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KVINT.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class PaymentController : ControllerBase
{
    private readonly IPaymentService _paymentService;

    public PaymentController(IPaymentService paymentService)
    {
        _paymentService = paymentService;
    }

    // POST: api/payment/process
    [HttpPost("process")]
    public async Task<ActionResult<PaymentDto>> Process([FromBody] ProcessPaymentRequest request)
    {
        var result = await _paymentService.ProcessPaymentAsync(request.OrderId, request.PaymentMethodId);
        return Ok(result);
    }

    // GET: api/payment/order/5
    [HttpGet("order/{orderId}")]
    public async Task<ActionResult<PaymentDto>> GetByOrder(int orderId)
    {
        var payment = await _paymentService.GetByOrderIdAsync(orderId);
        return payment != null ? Ok(payment) : NotFound();
    }
}

public class ProcessPaymentRequest
{
    public int OrderId { get; set; }
    public int PaymentMethodId { get; set; }
}
