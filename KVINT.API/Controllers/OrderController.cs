using System.Security.Claims;
using KVINT.Core.DTOs.Order;
using KVINT.Core.Enums;
using KVINT.Services.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KVINT.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class OrderController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrderController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    // GET: api/order/my
    [HttpGet("my")]
    [Authorize]
    public async Task<ActionResult<IEnumerable<OrderDto>>> GetMyOrders()
    {
        var customerId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var orders = await _orderService.GetMyOrdersAsync(customerId);
        return Ok(orders);
    }

    // GET: api/order/5
    [HttpGet("{id}")]
    [Authorize]
    public async Task<ActionResult<OrderDto>> GetById(int id)
    {
        var customerId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var order = await _orderService.GetByIdAsync(id, customerId);

        return order != null ? Ok(order) : NotFound();
    }

    // POST: api/order/create-from-cart
    [HttpPost("create-from-cart")]
    [Authorize]
    public async Task<ActionResult<OrderDto>> CreateFromCart([FromBody] CreateOrderDto dto)
    {
        var customerId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        
        var order = await _orderService.CreateOrderFromCartAsync(customerId, dto);
        return CreatedAtAction(nameof(GetById), new { id = order.Id }, order);
    }

    // GET: api/order (для администратора)
    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<IEnumerable<OrderDto>>> GetAllOrders()
    {
        var orders = await _orderService.GetAllOrdersAsync();
        return Ok(orders);
    }

    // PUT: api/order/5/status
    [HttpPut("{id}/status")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] OrderStatus status)
    {
        await _orderService.UpdateOrderStatusAsync(id, status);
        return Ok(new { message = "Order status updated" });
    }

    // PUT: api/order/5/payment-status
    [HttpPut("{id}/payment-status")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdatePaymentStatus(int id, [FromBody] PaymentStatus status)
    {
        await _orderService.UpdatePaymentStatusAsync(id, status);
        return Ok(new { message = "Payment status updated" });
    }
}